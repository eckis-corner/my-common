using MyCommon.Catalog;

namespace MyCommon.Tests;

public sealed class PeriodsTests
{
    private sealed class Values : IEditableFieldValues
    {
        private readonly Dictionary<string, string> _fields = [];

        public string Get(string key) => _fields.GetValueOrDefault(key, string.Empty);

        public void Set(string key, string? value)
        {
            _fields.Remove(key);
            if (value is not null)
            {
                _fields[key] = value;
            }
        }
    }

    [Fact]
    public void EveryOptionHasAPeriod()
    {
        Assert.All(ObjectCatalog.OptionSets["noticePeriod"], o => Assert.NotNull(Periods.Of(o)));
        Assert.All(ObjectCatalog.OptionSets["renewal"].Except(["unlimited", "ends"]), o => Assert.NotNull(Periods.Of(o)));
        Assert.All(ObjectCatalog.OptionSets["frequency"].Except(["once"]), o => Assert.NotNull(Periods.TimesPerYear(o)));
        Assert.Equal((12m, 0.5m, 52m, 13m), (Periods.TimesPerYear("monthly"), Periods.TimesPerYear("twoYearly"), Periods.TimesPerYear("weekly"), Periods.TimesPerYear("fourWeekly")));
    }

    /// <summary>Alte Freitexte: eindeutige ohne Rest, sonst bleibt der Text für die Notizen; nie eine kürzere Frist als angegeben.</summary>
    [Theory]
    [InlineData("3 Monate", "months3", false)]
    [InlineData("einen Monat", "months1", false)]
    [InlineData("1 Jahr", "months12", false)]
    [InlineData("6 Wochen", "weeks6", false)]
    [InlineData("14 Tage", "weeks2", false)]
    [InlineData("jederzeit", "anytime", false)]
    [InlineData("months3", "months3", false)]
    [InlineData("", "", false)]
    [InlineData("3 Monate zum Jahresende", "months3", true)]
    [InlineData("5 Monate", "months6", true)]
    [InlineData("jederzeit zum Monatsende", "anytime", true)]
    [InlineData("siehe AGB", "", true)]
    public void OldNoticeTextsBecomeOptions(string text, string option, bool keepsText)
    {
        var values = new Values();
        values.Set("noticePeriod", text);

        Assert.Equal(keepsText ? text : null, Periods.UpgradeNotice(values));
        Assert.Equal(option, values.Get("noticePeriod"));
        Assert.Null(Periods.UpgradeNotice(values));
    }
}
