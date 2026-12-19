using System.Globalization;
using MyCommon.Catalog;

namespace MyCommon.Ui;

/// <summary>Eine Zeile im Datenblatt: Bezeichnung und angezeigter Wert, optional mit Verweis auf ein Objekt.</summary>
public sealed record DatasheetRow(string Label, string Value, Guid? Reference = null, bool Multiline = false);

/// <summary>Ein Objekt zur Auswahl in Verweisfeldern.</summary>
public sealed record ObjectChoice(Guid Id, string Title, string TypeKey);

/// <summary>
/// Texte des Katalogs in der aktuellen Sprache (<see cref="CultureInfo.CurrentUICulture"/>) und die Anzeige von
/// Feldwerten. Formular, Datenblatt, Exporte und Suche der Apps nutzen dieselben Texte.
/// </summary>
public sealed class CatalogText
{
    private static CultureInfo Culture => CultureInfo.CurrentUICulture;

    /// <summary>Text zum Schlüssel; der Schlüssel selbst, wenn es keinen Text gibt (wie bei <c>IStringLocalizer</c>).</summary>
    public string this[string key] => CatalogTexts.Find(key, Culture) ?? key;

    public string Area(int number) => this[$"Area_{number.ToString(CultureInfo.InvariantCulture)}"];

    public string AreaText(int number) => this[$"AreaText_{number.ToString(CultureInfo.InvariantCulture)}"];

    public string Type(string key) => this[$"Type_{key}"];

    public string Type(ObjectTypeDefinition type)
    {
        ArgumentNullException.ThrowIfNull(type);
        return Type(type.Key);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822", Justification = "Teil der Instanz-API, die per DI injiziert wird.")]
    public string Field(ObjectTypeDefinition type, FieldDefinition field) => CatalogTexts.Field(type, field, Culture);

    public string? Hint(FieldDefinition field) => field is { HasHint: true } ? this[$"FieldHint_{field.Key}"] : null;

    /// <summary>
    /// Werte einer Auswahlliste in der Reihenfolge fürs Formular: wie im Katalog oder, wo er es vorsieht
    /// (<see cref="ObjectCatalog.IsSortedByName"/>), alphabetisch nach dem Text in der aktuellen Sprache mit „Sonstige“ am Ende.
    /// </summary>
    public IReadOnlyList<string> Options(string? set)
    {
        var options = ObjectCatalog.Options(set) ?? [];
        if (!ObjectCatalog.IsSortedByName(set))
        {
            return options;
        }

        var comparer = StringComparer.Create(Culture, CompareOptions.IgnoreCase);
        return [.. options.OrderBy(o => o == "other").ThenBy(o => Option(set!, o), comparer)];
    }

    /// <summary>Text eines Auswahlwerts; ein alter Wert, der nicht in der Liste steht, erscheint unverändert.</summary>
    public string Option(string set, string value)
    {
        var key = $"Option_{set}_{value}";
        return this[key] is var text && text != key ? text : value;
    }

    public string Expiry(ObjectTypeDefinition type) => type is { HasExpiryLabel: true } ? this[$"Expiry_{type.Key}"] : this["Expiry_default"];

    public string Error(string code) => this[$"FieldError_{code}"];

    public string Yes => this["Yes"];

    public string No => this["No"];

    public string ReferenceMissing => this["ReferenceMissing"];

    /// <summary>Hinweis unter einem Verweisfeld: auf welche Typen es verweist.</summary>
    public string ReferenceHelp(FieldDefinition field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return string.Format(Culture, this["ReferenceHelp"], string.Join(", ", field.ReferenceTypes.Select(Type)));
    }

    /// <summary>Hinweis unter einem Feld: „Empfohlen.“ bei empfohlenen Feldern, dazu der Hinweis des Felds.</summary>
    public string? HelperText(FieldDefinition field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return field.Recommended && !field.Required
            ? string.Join(" ", new[] { this["CompletenessRecommended"], Hint(field) }.Where(h => !string.IsNullOrEmpty(h)))
            : Hint(field);
    }

    /// <summary>Angezeigter Wert eines Felds: Auswahl und Ja/Nein übersetzt, Verweise als Titel, Zahlen und Daten in der Kultur.</summary>
    public string Display(FieldDefinition field, string? value, Func<Guid, string?> titleOf)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(titleOf);
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return field.Type switch
        {
            FieldType.Choice when field.OptionSet is not null => Option(field.OptionSet, value),
            FieldType.YesNo => value == "true" ? Yes : No,
            FieldType.Reference => Guid.TryParse(value, out var id) ? titleOf(id) ?? ReferenceMissing : value,
            _ => FieldValues.Format(field, value, CultureInfo.CurrentCulture),
        };
    }

    /// <summary>
    /// Zeilen des Datenblatts für die ausgefüllten, sichtbaren Felder des Katalogs in der Reihenfolge des Schemas.
    /// Gemeinsame Angaben der App (Notizen, Wiedervorlage …) hängt die App selbst an.
    /// </summary>
    /// <remarks><paramref name="locationOf"/> liefert den Verweis eines Ablageort-, Firmen- oder Eintragsfelds, falls die App ihn speichert.</remarks>
    public IReadOnlyList<DatasheetRow> FieldRows(ObjectTypeDefinition type, IFieldValues values, Func<Guid, string?> titleOf, Func<string, Guid?>? locationOf = null)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(values);
        var rows = new List<DatasheetRow>();
        foreach (var field in type.Fields.Where(f => FieldValues.IsVisible(f, values)))
        {
            var value = values.Get(field.Key);
            if (value.Length == 0)
            {
                continue;
            }

            Guid? reference = field.Type switch
            {
                FieldType.Reference when Guid.TryParse(value, out var id) => id,
                _ when field.LinkTypes.Count > 0 => locationOf?.Invoke(field.Key),
                _ => null,
            };
            rows.Add(new DatasheetRow(Field(type, field), Display(field, value, titleOf), reference, field.Type == FieldType.LongText));
        }

        return rows;
    }
}
