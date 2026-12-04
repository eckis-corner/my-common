using System.Globalization;
using System.Text.RegularExpressions;

namespace MyCommon.Catalog;

/// <summary>Zeitspanne einer Auswahlliste: Monate und Tage, etwa „6 Wochen“ = 42 Tage.</summary>
public readonly record struct Period(int Months, int Days)
{
    public static Period None { get; }

    /// <summary>Ungefähre Länge in Tagen, nur zum Vergleichen.</summary>
    public int ApproximateDays => (Months * 30) + Days;

    public DateOnly AddTo(DateOnly date, int times = 1) => date.AddMonths(Months * times).AddDays(Days * times);

    public DateOnly SubtractFrom(DateOnly date) => date.AddMonths(-Months).AddDays(-Days);
}

/// <summary>
/// Zeitspannen hinter den Auswahllisten <c>noticePeriod</c>, <c>renewal</c> und <c>frequency</c>. Kündigungsfristen waren
/// bis Version 0.7 Freitext; <see cref="UpgradeNotice"/> macht daraus Werte der Liste.
/// </summary>
public static partial class Periods
{
    public const string NoticeField = "noticePeriod";
    public const string NoticeSet = "noticePeriod";

    /// <summary>Jederzeit kündbar, ohne Frist.</summary>
    public const string Anytime = "anytime";

    /// <summary>Zeitspanne eines Werts wie <c>months3</c> oder <c>weeks6</c>; <c>anytime</c> ist 0, Unbekanntes null.</summary>
    public static Period? Of(string? option)
    {
        if (option == Anytime)
        {
            return Period.None;
        }

        var match = OptionPattern().Match(option ?? string.Empty);
        return match.Success ? Of(match.Groups[1].Value[0], int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture)) : null;
    }

    /// <summary>Abstand zwischen zwei Zahlungen; null bei „einmalig“ und ohne Rhythmus.</summary>
    public static Period? OfFrequency(string? frequency) => frequency switch
    {
        "weekly" => new(0, 7),
        "fourWeekly" => new(0, 28),
        "monthly" => new(1, 0),
        "twoMonthly" => new(2, 0),
        "quarterly" => new(3, 0),
        "halfYearly" => new(6, 0),
        "yearly" => new(12, 0),
        "twoYearly" => new(24, 0),
        _ => null,
    };

    /// <summary>Zahlungen je Jahr; null bei „einmalig“ und ohne Rhythmus.</summary>
    public static decimal? TimesPerYear(string? frequency) => OfFrequency(frequency) switch
    {
        { Months: > 0 } period => 12m / period.Months,
        { } period => 364m / period.Days,
        null => null,
    };

    /// <summary>
    /// Stellt eine alte Kündigungsfrist im Freitext auf die Auswahlliste um. Liefert den alten Text, wenn dabei etwas
    /// verloren geht (er gehört dann in die Notizen), sonst null. Werte der Liste bleiben, wie sie sind.
    /// </summary>
    public static string? UpgradeNotice(IEditableFieldValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var text = values.Get(NoticeField).Trim();
        var options = ObjectCatalog.OptionSets[NoticeSet];
        if (text.Length == 0 || options.Contains(text))
        {
            return null;
        }

        var match = TextPattern().Match(text);
        if (!match.Success)
        {
            values.Set(NoticeField, AnytimePattern().IsMatch(text) ? Anytime : null);
            return text.Equals("jederzeit", StringComparison.OrdinalIgnoreCase) ? null : text;
        }

        var period = Of(char.ToLowerInvariant(match.Groups[2].Value[0]), Number(match.Groups[1].Value));
        var same = options.FirstOrDefault(o => o != Anytime && Of(o) == period);
        // Gibt es die Frist nicht in der Liste, zählt die nächstlängere: lieber zu früh erinnern als zu spät.
        values.Set(NoticeField, same ?? options.Where(o => Of(o)!.Value.ApproximateDays >= period.ApproximateDays).MinBy(o => Of(o)!.Value.ApproximateDays) ?? options[^1]);
        return same is not null && match.Length == text.Length ? null : text;
    }

    private static Period Of(char unit, int amount) => unit switch
    {
        'm' => new(amount, 0),
        'j' or 'y' => new(amount * 12, 0),
        'w' => new(0, amount * 7),
        _ => new(0, amount),
    };

    private static int Number(string text) => text.ToLowerInvariant() switch
    {
        "zwei" or "two" => 2,
        "drei" or "three" => 3,
        "vier" or "four" => 4,
        "sechs" or "six" => 6,
        var other => int.TryParse(other, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? Math.Min(number, 1000) : 1,
    };

    [GeneratedRegex("^(days|weeks|months)([0-9]{1,3})$")]
    private static partial Regex OptionPattern();

    [GeneratedRegex(@"\b(\d{1,3}|eine?[nmr]?|one|zwei|two|drei|three|vier|four|sechs|six)\s*(Monate?n?|months?|Wochen?|weeks?|Tage?n?|days?|Jahre?n?|years?)\b", RegexOptions.IgnoreCase)]
    private static partial Regex TextPattern();

    [GeneratedRegex("jederzeit|täglich|any ?time", RegexOptions.IgnoreCase)]
    private static partial Regex AnytimePattern();
}
