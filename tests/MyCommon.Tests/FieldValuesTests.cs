using MyCommon.Catalog;

namespace MyCommon.Tests;

public sealed class FieldValuesTests
{
    private sealed class Values(Dictionary<string, string> fields) : IFieldValues
    {
        public string Get(string key) => fields.TryGetValue(key, out var value) ? value : string.Empty;
    }

    [Theory]
    [InlineData("DE89370400440532013000", true)]
    [InlineData("de89 3704 0044 0532 0130 00", true)]
    [InlineData("DE89370400440532013001", false)]
    [InlineData("", false)]
    public void IbanCheckDigits(string iban, bool valid) => Assert.Equal(valid, FieldValues.IsIban(iban));

    [Fact]
    public void RequiredChoiceMustBeFromItsOptionSet()
    {
        var insurance = ObjectCatalog.Find("insurance")!;
        var kind = insurance.Field("insuranceKind")!;
        Assert.Equal("required", FieldValues.Validate(kind, null));
        Assert.Equal("invalid", FieldValues.Validate(kind, "spaceship"));
        Assert.Null(FieldValues.Validate(kind, "car"));
    }

    [Fact]
    public void HiddenFieldsAreNotValidated()
    {
        var insurance = ObjectCatalog.Find("insurance")!;
        var liability = new Values(new() { ["insuranceKind"] = "liability", ["insurer"] = "HUK", ["vehicle"] = "no-guid" });
        Assert.False(FieldValues.ValidateFields(insurance, liability).ContainsKey("vehicle"));

        var car = new Values(new() { ["insuranceKind"] = "car", ["insurer"] = "HUK", ["vehicle"] = "no-guid" });
        Assert.Equal("invalid", FieldValues.ValidateFields(insurance, car)["vehicle"]);
    }

    [Fact]
    public void MissingRequiredFieldsAreReported()
    {
        var bankAccount = ObjectCatalog.Find("bankAccount")!;
        Assert.Equal("required", FieldValues.ValidateFields(bankAccount, new Values([]))["bank"]);
    }
}
