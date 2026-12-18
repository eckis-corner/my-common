using System.Globalization;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor;
using MudBlazor.Services;
using MyCommon.Catalog;
using MyCommon.Ui;
using MyCommon.Ui.Components;
using MyCommon.Ui.Theme;

namespace MyCommon.Tests;

public sealed class UiTests : BunitContext
{
    private sealed class Values : IEditableFieldValues
    {
        public Dictionary<string, string> Fields { get; } = [];

        public string Get(string key) => Fields.TryGetValue(key, out var value) ? value : string.Empty;

        public void Set(string key, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Fields.Remove(key);
            }
            else
            {
                Fields[key] = value.Trim();
            }
        }
    }

    public UiTests()
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("de-DE");
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddMyCommonUi();
        Render<MudPopoverProvider>();
    }

    /// <summary>Die Arten der Versicherung stehen alphabetisch in der Sprache der Oberfläche, „Sonstige“ am Ende; andere Listen bleiben geordnet.</summary>
    [Theory]
    [InlineData("de-DE")]
    [InlineData("en")]
    public void InsuranceKindsAreSortedByTheirName(string culture)
    {
        CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
        var text = Services.GetRequiredService<CatalogText>();

        var names = text.Options("insuranceKind").Select(o => text.Option("insuranceKind", o)).ToList();

        Assert.Equal(ObjectCatalog.Options("insuranceKind")!.Count, names.Count);
        Assert.Equal("other", text.Options("insuranceKind")[^1]);
        var sorted = names[..^1].Order(StringComparer.Create(CultureInfo.CurrentUICulture, CompareOptions.IgnoreCase)).ToList();
        Assert.Equal(sorted, names[..^1]);
        Assert.Equal(ObjectCatalog.Options("frequency"), text.Options("frequency"));
        Assert.Empty(text.Options("unknown"));
    }

    [Fact]
    public void FormShowsOnlyVisibleFieldsOfTheType()
    {
        var insurance = ObjectCatalog.Find("insurance")!;
        var values = new Values();
        values.Set("insuranceKind", "liability");
        var form = Render<CatalogFields>(p => p.Add(c => c.Type, insurance).Add(c => c.Values, values));
        Assert.NotEmpty(form.FindAll("[data-testid=field-insurer]"));
        Assert.Empty(form.FindAll("[data-testid=field-licensePlate]"));

        values.Set("insuranceKind", "car");
        form.Render();
        Assert.NotEmpty(form.FindAll("[data-testid=field-licensePlate]"));
    }

    [Fact]
    public void TypingSetsTheCanonicalValue()
    {
        var bankAccount = ObjectCatalog.Find("bankAccount")!;
        var values = new Values();
        var form = Render<CatalogFields>(p => p.Add(c => c.Type, bankAccount).Add(c => c.Values, values));
        form.Find("input[data-testid=field-iban]").Change("de89 3704 0044 0532 0130 00");
        Assert.Equal("DE89370400440532013000", values.Get("iban"));
    }

    [Fact]
    public void ErrorsAreShownWithTheirText()
    {
        var bankAccount = ObjectCatalog.Find("bankAccount")!;
        var form = Render<CatalogFields>(p => p
            .Add(c => c.Type, bankAccount)
            .Add(c => c.Values, new Values())
            .Add(c => c.Errors, new Dictionary<string, string> { ["bank"] = "required" }));
        Assert.Contains("Pflichtfeld", form.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void LocationFieldsUseTheTemplateOfTheApp()
    {
        var safeDeposit = ObjectCatalog.Find("safeDeposit")!;
        var form = Render<CatalogFields>(p => p
            .Add(c => c.Type, safeDeposit)
            .Add(c => c.Values, new Values())
            .Add(c => c.LocationField, context => $"<span class=\"place\">{context.Field.Key}</span>"));
        // Ablageort und Firma (die Bank) gestaltet die App; welches Feld, sagt der Kontext.
        Assert.Equal(["bank", "keyLocation"], form.FindAll(".place").Select(p => p.TextContent));
    }

    [Fact]
    public void DatasheetRowsFollowTheSchema()
    {
        var insurance = ObjectCatalog.Find("insurance")!;
        var values = new Values();
        values.Set("insuranceKind", "car");
        values.Set("insurer", "HUK");
        values.Set("premium", "123.5");
        var rows = Services.GetRequiredService<CatalogText>().FieldRows(insurance, values, _ => null);
        Assert.Equal(["KFZ", "HUK", "123,50 €"], rows.Select(r => r.Value).Take(3));
    }

    [Fact]
    public void ThemeUsesTheAccentOfTheApp()
    {
        var theme = EckisTheme.Create(AppAccent.MyLife);
        Assert.Equal("#faa500ff", theme.PaletteLight.Primary.ToString(MudBlazor.Utilities.MudColorOutputFormats.HexA));
    }
}
