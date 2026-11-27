using System.Globalization;
using MyCommon.Catalog;

namespace MyCommon.Tests;

public sealed class CatalogTests
{
    [Fact]
    public void TypeKeysAreUnique()
    {
        var duplicates = ObjectCatalog.Types.GroupBy(t => t.Key).Where(g => g.Count() > 1).Select(g => g.Key);
        Assert.Empty(duplicates);
    }

    [Fact]
    public void EveryTypeBelongsToAKnownArea()
    {
        Assert.All(ObjectCatalog.Types, t => Assert.NotNull(ObjectCatalog.FindArea(t.Area)));
    }

    [Fact]
    public void ChoiceFieldsUseKnownOptionSets()
    {
        var fields = ObjectCatalog.Types.SelectMany(t => t.Fields).Where(f => f.Type == FieldType.Choice);
        Assert.All(fields, f => Assert.True(f.OptionSet is not null && ObjectCatalog.OptionSets.ContainsKey(f.OptionSet), f.Key));
    }

    [Fact]
    public void ReferencesPointToKnownTypes()
    {
        var targets = ObjectCatalog.Types.SelectMany(t => t.Fields).SelectMany(f => f.ReferenceTypes);
        Assert.All(targets, key => Assert.NotNull(ObjectCatalog.Find(key)));
    }

    [Fact]
    public void EveryCatalogEntryHasTexts()
    {
        var keys = CatalogTexts.All.Keys.ToHashSet(StringComparer.Ordinal);
        var missing = new List<string>();
        void Require(string key)
        {
            if (!keys.Contains(key))
            {
                missing.Add(key);
            }
        }

        foreach (var area in ObjectCatalog.Areas)
        {
            Require($"Area_{area.Number}");
            Require($"AreaText_{area.Number}");
        }

        foreach (var type in ObjectCatalog.Types)
        {
            Require($"Type_{type.Key}");
            if (type.HasExpiryLabel)
            {
                Require($"Expiry_{type.Key}");
            }

            foreach (var field in type.Fields)
            {
                if (!keys.Contains($"Field_{type.Key}_{field.Key}"))
                {
                    Require($"Field_{field.Key}");
                }

                if (field.HasHint)
                {
                    Require($"FieldHint_{field.Key}");
                }
            }
        }

        foreach (var (set, values) in ObjectCatalog.OptionSets)
        {
            foreach (var value in values)
            {
                Require($"Option_{set}_{value}");
            }
        }

        Require("Expiry_default");
        foreach (var key in CatalogTexts.GeneralKeys)
        {
            Require(key);
        }

        Assert.Empty(missing);
    }

    [Fact]
    public void ThereAreNoTextsWithoutACatalogEntry()
    {
        var used = new HashSet<string>(CatalogTexts.GeneralKeys, StringComparer.Ordinal) { "Expiry_default" };
        foreach (var area in ObjectCatalog.Areas)
        {
            used.Add($"Area_{area.Number}");
            used.Add($"AreaText_{area.Number}");
        }

        foreach (var type in ObjectCatalog.Types)
        {
            used.Add($"Type_{type.Key}");
            used.Add($"Expiry_{type.Key}");
            foreach (var field in type.Fields)
            {
                used.Add($"Field_{type.Key}_{field.Key}");
                used.Add($"Field_{field.Key}");
                used.Add($"FieldHint_{field.Key}");
            }
        }

        foreach (var (set, values) in ObjectCatalog.OptionSets)
        {
            foreach (var value in values)
            {
                used.Add($"Option_{set}_{value}");
            }
        }

        Assert.Empty(CatalogTexts.All.Keys.Where(k => !used.Contains(k)).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void TextsExistInBothLanguages()
    {
        Assert.All(CatalogTexts.All, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.Value.De), entry.Key);
            Assert.False(string.IsNullOrWhiteSpace(entry.Value.En), entry.Key);
        });
    }

    [Fact]
    public void TextsFollowTheCultureWithGermanAsNeutral()
    {
        Assert.Equal("Versicherung", CatalogTexts.Find("Type_insurance", CultureInfo.GetCultureInfo("de-DE")));
        Assert.Equal("Insurance policy", CatalogTexts.Find("Type_insurance", CultureInfo.GetCultureInfo("en-GB")));
        Assert.Equal("Versicherung", CatalogTexts.Find("Type_insurance", CultureInfo.InvariantCulture));
        Assert.Null(CatalogTexts.Find("Type_unknown", CultureInfo.InvariantCulture));
    }

    [Fact]
    public void FieldLabelPrefersTheTypeSpecificText()
    {
        var de = CultureInfo.GetCultureInfo("de");
        foreach (var type in ObjectCatalog.Types)
        {
            foreach (var field in type.Fields)
            {
                var expected = CatalogTexts.Find($"Field_{type.Key}_{field.Key}", de) ?? CatalogTexts.Find($"Field_{field.Key}", de);
                Assert.Equal(expected, CatalogTexts.Field(type, field, de));
            }
        }
    }
}
