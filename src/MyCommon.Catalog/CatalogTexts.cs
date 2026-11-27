using System.Globalization;
using System.Text.Json;

namespace MyCommon.Catalog;

/// <summary>
/// Texte des Katalogs in Deutsch und Englisch: Bereiche (<c>Area_</c>, <c>AreaText_</c>), Objekttypen (<c>Type_</c>),
/// Ablaufdatum (<c>Expiry_</c>), Felder (<c>Field_</c>, <c>Field_{Typ}_{Feld}</c>), Hinweise (<c>FieldHint_</c>) und
/// Auswahlwerte (<c>Option_{Liste}_{Wert}</c>), dazu die allgemeinen Texte der Feldtypen (<see cref="GeneralKeys"/>).
/// </summary>
/// <remarks>
/// Quelle ist <c>catalog-texts.json</c>. Die Datei liegt eingebettet in der Bibliothek und zusätzlich als Inhaltsdatei
/// im Paket, damit Apps sie in ihre eigenen Ressourcen übernehmen können (myLife: <c>tools/resources.py</c>).
/// Deutsch ist die neutrale Sprache: Für jede Kultur außer Englisch gilt der deutsche Text.
/// </remarks>
public static class CatalogTexts
{
    private const string ResourceName = "MyCommon.Catalog.catalog-texts.json";

    private static readonly Lazy<IReadOnlyDictionary<string, LocalizedText>> Texts = new(Load);

    /// <summary>Fehlercodes von <see cref="FieldValues.Validate"/>; Text unter <c>FieldError_{Code}</c>.</summary>
    public static IReadOnlyList<string> ErrorCodes { get; } =
        ["required", "too-long", "number", "date", "iban", "bic", "email", "url", "phone", "last4", "invalid"];

    /// <summary>
    /// Allgemeine Texte der Feldtypen: Ja/Nein, Verweise (<c>ReferenceHelp</c> mit Platzhalter für die Typen),
    /// empfohlene Felder und die Fehlertexte.
    /// </summary>
    public static IReadOnlyList<string> GeneralKeys { get; } =
        ["Yes", "No", "ReferenceHelp", "ReferenceMissing", "CompletenessRecommended", .. ErrorCodes.Select(c => $"FieldError_{c}")];

    /// <summary>Alle Texte nach Schlüssel.</summary>
    public static IReadOnlyDictionary<string, LocalizedText> All => Texts.Value;

    /// <summary>Text zum Schlüssel in der Sprache der Kultur, sonst null.</summary>
    public static string? Find(string key, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        return All.TryGetValue(key, out var text) ? text.For(culture) : null;
    }

    /// <summary>Bezeichnung eines Felds: zuerst die eigene des Typs, sonst die allgemeine; der Schlüssel, wenn keine existiert.</summary>
    public static string Field(ObjectTypeDefinition type, FieldDefinition field, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(field);
        return Find($"Field_{type.Key}_{field.Key}", culture) ?? Find($"Field_{field.Key}", culture) ?? field.Key;
    }

    private static Dictionary<string, LocalizedText> Load()
    {
        using var stream = typeof(CatalogTexts).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"{ResourceName} fehlt.");
        return JsonSerializer.Deserialize<Dictionary<string, LocalizedText>>(stream, JsonOptions)
            ?? throw new InvalidOperationException($"{ResourceName} ist leer.");
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
}

/// <summary>Ein Text in Deutsch und Englisch.</summary>
public sealed record LocalizedText(string De, string En)
{
    public string For(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        return culture.TwoLetterISOLanguageName == "en" ? En : De;
    }
}
