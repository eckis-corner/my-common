using System.Globalization;
using MyCommon.Catalog;

namespace MyCommon.Tests;

public sealed class CatalogTests
{
    /// <summary>Alle Typen: die gemeinsamen und die Zusatztypen nur für myDocs.</summary>
    private static IEnumerable<ObjectTypeDefinition> AllTypes => ObjectCatalog.Types.Concat(ObjectCatalog.MyDocsTypes);

    private static IEnumerable<AreaDefinition> AllAreas => ObjectCatalog.Areas.Concat(ObjectCatalog.MyDocsAreas);

    [Fact]
    public void TypeKeysAreUnique()
    {
        var duplicates = AllTypes.GroupBy(t => t.Key).Where(g => g.Count() > 1).Select(g => g.Key);
        Assert.Empty(duplicates);
    }

    [Fact]
    public void AreaNumbersAndKeysAreUnique()
    {
        Assert.Equal(AllAreas.Count(), AllAreas.Select(a => a.Number).Distinct().Count());
        Assert.Equal(AllAreas.Count(), AllAreas.Select(a => a.Key).Distinct().Count());
    }

    [Fact]
    public void EveryTypeBelongsToAKnownArea()
    {
        Assert.All(ObjectCatalog.Types, t => Assert.NotNull(ObjectCatalog.FindArea(t.Area)));
        // Zusatztypen stehen in den eigenen Bereichen oder neben verwandten gemeinsamen Typen (Steuerjahr bei Steuern).
        Assert.All(ObjectCatalog.MyDocsTypes, t => Assert.Contains(AllAreas, a => a.Number == t.Area));
    }

    [Fact]
    public void ChoiceFieldsUseKnownOptionSets()
    {
        var fields = AllTypes.SelectMany(t => t.Fields).Where(f => f.Type == FieldType.Choice);
        Assert.All(fields, f => Assert.NotNull(ObjectCatalog.Options(f.OptionSet)));
        // Die gemeinsamen Typen nutzen nur die gemeinsamen Listen.
        Assert.All(ObjectCatalog.Types.SelectMany(t => t.Fields).Where(f => f.Type == FieldType.Choice), f => Assert.Contains(f.OptionSet!, ObjectCatalog.OptionSets.Keys));
    }

    [Fact]
    public void ReferencesPointToKnownTypes()
    {
        var keys = AllTypes.Select(t => t.Key).ToHashSet(StringComparer.Ordinal);
        Assert.All(AllTypes.SelectMany(t => t.Fields).SelectMany(f => f.ReferenceTypes), key => Assert.Contains(key, keys));
    }

    [Fact]
    public void MyDocsTypesStayOutOfTheSharedCatalog()
    {
        // myLife sieht nur Areas und Types: Dort ist jeder Bereich ein Schlüssel der Verschlüsselung (myDocs: 7, 76).
        Assert.All(ObjectCatalog.Areas, a => Assert.True(a.MyLifeRelevant, a.Key));
        Assert.All(ObjectCatalog.Types, t => Assert.True(t.MyLifeRelevant, t.Key));
        Assert.NotEmpty(ObjectCatalog.MyDocsTypes);
        Assert.All(ObjectCatalog.MyDocsAreas, a => Assert.False(a.MyLifeRelevant, a.Key));
        Assert.All(ObjectCatalog.MyDocsTypes, t => Assert.False(t.MyLifeRelevant, t.Key));
        Assert.All(ObjectCatalog.MyDocsTypes, t => Assert.Null(ObjectCatalog.Find(t.Key)));
        Assert.All(ObjectCatalog.MyDocsAreas, a => Assert.Null(ObjectCatalog.FindArea(a.Number)));
        Assert.DoesNotContain(ObjectCatalog.MyDocsOptionSets.Keys, ObjectCatalog.OptionSets.ContainsKey);

        // Ein gemeinsamer Typ verweist nie ausdrücklich auf einen Zusatztyp, sonst käme in myLife ein Verweis ins Leere.
        var myDocsOnly = ObjectCatalog.MyDocsTypes.Select(t => t.Key).ToHashSet(StringComparer.Ordinal);
        Assert.DoesNotContain(ObjectCatalog.Types.SelectMany(t => t.Fields).SelectMany(f => f.ReferenceTypes), myDocsOnly.Contains);
    }

    [Fact]
    public void MyDocsTypesGetTheirRecommendedFields()
    {
        var purchase = Assert.Single(ObjectCatalog.MyDocsTypes, t => t.Key == "purchase");
        Assert.True(purchase.Field("purchaseDate")!.Recommended);
        Assert.False(purchase.Field("serialNumber")!.Recommended);
    }

    [Fact]
    public void TaxYearSitsBesideTaxesAndNeedsTheYear()
    {
        var taxYear = Assert.Single(ObjectCatalog.MyDocsTypes, t => t.Key == "taxYear");
        Assert.Equal(ObjectCatalog.Find("taxes")!.Area, taxYear.Area);
        Assert.False(taxYear.MyLifeRelevant);
        Assert.True(taxYear.Field("year")!.Required);
        Assert.Equal(["taxes"], taxYear.Field("taxRecord")!.ReferenceTypes);
    }

    [Fact]
    public void CorrespondenceAndEducationSitInSharedAreasForMyDocsOnly()
    {
        // myDocs: Entscheidung 236 – Korrespondenz je Angelegenheit bei den Urkunden, Schule / Ausbildung je Person und Station bei „Über mich“.
        var correspondence = Assert.Single(ObjectCatalog.MyDocsTypes, t => t.Key == "correspondence");
        var education = Assert.Single(ObjectCatalog.MyDocsTypes, t => t.Key == "education");
        Assert.Equal((6, 0), (correspondence.Area, education.Area));
        Assert.False(correspondence.MyLifeRelevant || education.MyLifeRelevant);
        Assert.Equal(["contact", "company"], correspondence.Field("counterpart")!.ReferenceTypes);
        Assert.True(correspondence.Field("counterpart")!.Recommended);
        // Endet auf „Number“: Der Posteingang von myDocs vergleicht solche Felder mit dem erkannten Text (175).
        Assert.EndsWith("Number", correspondence.Field("caseNumber")!.Key, StringComparison.Ordinal);
        Assert.True(education.Field("educationKind")!.Required);
        Assert.Equal(["school", "university", "vocational", "furtherEducation", "other"], ObjectCatalog.Options("educationKind"));
        Assert.DoesNotContain("educationKind", ObjectCatalog.OptionSets.Keys);
    }

    [Fact]
    public void TechDevicesAndNetworksHaveTheirOwnArea()
    {
        // myDocs: Entscheidung 249 – Bereich 17 „Technik & Netzwerk“, ein Eintrag je Gerät mit Technik und Kauf, einer je Netz.
        var area = Assert.Single(ObjectCatalog.MyDocsAreas, a => a.Number == 17);
        Assert.Equal("tech", area.Key);
        var device = Assert.Single(ObjectCatalog.MyDocsTypes, t => t.Key == "techDevice");
        var network = Assert.Single(ObjectCatalog.MyDocsTypes, t => t.Key == "network");
        Assert.Equal((17, 17), (device.Area, network.Area));
        Assert.True(device.HasExpiryLabel);
        Assert.True(device.Field("techDeviceKind")!.Required);
        Assert.True(device.Field("makeModel")!.Recommended);
        Assert.Equal(["network"], device.Field("network")!.ReferenceTypes);
        Assert.Equal(["device"], device.Field("emergencyDevice")!.ReferenceTypes);
        Assert.Equal(["techDevice"], network.Field("router")!.ReferenceTypes);
        // Adressen nur bei Geräten im Netz; die Seriennummer zählt für die Vorschläge im Posteingang (175).
        Assert.Equal(["lan", "wifi"], device.Field("ipAddress")!.VisibleWhen!.Values);
        Assert.EndsWith("Number", device.Field("serialNumber")!.Key, StringComparison.Ordinal);
        Assert.DoesNotContain("techDeviceKind", ObjectCatalog.OptionSets.Keys);
    }

    [Fact]
    public void TheRegistrarOfADomainIsACompany()
    {
        // myDocs: Entscheidung 303 – Registrar aus „Kontakte & Firmen“, dazu Kundennummer und Auftrags-/Vertragsnummer.
        var domain = ObjectCatalog.Find("domain")!;
        Assert.Equal(["domainName", "registrar", "customerNumber", "contractNumber"], domain.Fields.Select(f => f.Key));
        var registrar = domain.Field("registrar")!;
        Assert.Equal((FieldType.Company, null), (registrar.Type, registrar.Industry));
        Assert.Equal("Auftrags-/Vertragsnummer", CatalogTexts.Field(domain, domain.Field("contractNumber")!, CultureInfo.GetCultureInfo("de")));
    }

    [Fact]
    public void AServiceKnowsItsServerDomainAndLogin()
    {
        // myDocs: Entscheidung 305 – selbst betriebener Service: verknüpft mit Server, Domain, Reverse Proxy und Passwortmanager.
        var service = Assert.Single(ObjectCatalog.MyDocsTypes, t => t.Key == "service");
        Assert.Equal(17, service.Area);
        Assert.Equal(["techDevice"], service.Field("server")!.ReferenceTypes);
        Assert.Equal(["domain"], service.Field("domain")!.ReferenceTypes);
        Assert.Equal(["passwordManager"], service.Field("passwordManager")!.ReferenceTypes);
        Assert.Equal(["service"], service.Field("reverseProxy")!.ReferenceTypes);
        Assert.Equal(["reverseProxy"], service.Field("reverseProxy")!.VisibleWhen!.Values);
        Assert.Equal("dockerCompose", ObjectCatalog.Options("installKind")![0]);
    }

    [Fact]
    public void WhatExistsAsAnEntryIsChosenFromTheEntries()
    {
        // myDocs: Entscheidung 306 – Firmen, Personen, Ablageorte und Geräte sind Auswahllisten.
        static FieldDefinition Field(string type, string field) => AllTypes.Single(t => t.Key == type).Field(field)!;
        Assert.All(new[] { Field("purchase", "retailer"), Field("techDevice", "retailer"), Field("invoice", "issuer"), Field("pension", "provider"), Field("taxes", "taxOffice"),
            Field("idDocument", "authority"), Field("onlineAccount", "service"), Field("cryptoWallet", "provider") }, f => Assert.Equal(["company"], f.LinkTypes));
        string[] people = ["holder", "coHolder", "powerOfAttorney", "cardholder", "borrower", "policyholder", "insuredPerson", "keeper", "owner", "decidedBy", "caretaker", "responsible", "patient", "student"];
        Assert.All(AllTypes.SelectMany(t => t.Fields).Where(f => people.Contains(f.Key)), f => Assert.Equal(["contact"], f.LinkTypes));
        Assert.Equal(["device"], Field("onlineAccount", "twoFactorDevice").LinkTypes);
        Assert.Equal(["location", "contact"], Field("vehicle", "spareKey").LinkTypes);
        // Wer ein Kontakt sein kann, kann auch eine Firma sein (Arbeitgeber, Werkstatt, Praxis …).
        Assert.All(AllTypes.SelectMany(t => t.Fields).Where(f => f.Type == FieldType.Reference && f.ReferenceTypes.Contains("contact")), f => Assert.Contains("company", f.ReferenceTypes));
        // Ein Verweisfeld trägt die ID im Wert und braucht keine getrennte Verknüpfung.
        Assert.Empty(Field("service", "server").LinkTypes);
        Assert.All(AllTypes.SelectMany(t => t.Fields).Where(f => f.Type == FieldType.Entry), f => Assert.NotEmpty(f.LinkTypes));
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

        foreach (var area in AllAreas)
        {
            Require($"Area_{area.Number}");
            Require($"AreaText_{area.Number}");
        }

        foreach (var type in AllTypes)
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

        foreach (var (set, values) in ObjectCatalog.OptionSets.Concat(ObjectCatalog.MyDocsOptionSets))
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
        foreach (var area in AllAreas)
        {
            used.Add($"Area_{area.Number}");
            used.Add($"AreaText_{area.Number}");
        }

        foreach (var type in AllTypes)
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

        foreach (var (set, values) in ObjectCatalog.OptionSets.Concat(ObjectCatalog.MyDocsOptionSets))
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
        foreach (var type in AllTypes)
        {
            foreach (var field in type.Fields)
            {
                var expected = CatalogTexts.Find($"Field_{type.Key}_{field.Key}", de) ?? CatalogTexts.Find($"Field_{field.Key}", de);
                Assert.Equal(expected, CatalogTexts.Field(type, field, de));
            }
        }
    }
}
