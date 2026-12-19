namespace MyCommon.Catalog;

/// <summary>
/// Katalog der Bereiche und Objekttypen nach docs/objekttypen.md. Ein neuer Objekttyp ist nur ein neuer Eintrag
/// hier und seine Texte in <c>catalog-texts.json</c>, kein neuer Oberflächencode.
/// Schlüssel und Werte von Auswahllisten landen im verschlüsselten JSON: nur ergänzen, nie umbenennen.
/// </summary>
public static class ObjectCatalog
{
    public const int ChecklistArea = 12;

    /// <summary>Bereich der Tabelle „Ablageorte“ (Entscheidung 143).</summary>
    public const int LocationArea = 14;

    /// <summary>Objekttyp eines Ablageorts; jedes Feld vom Typ <see cref="FieldType.Location"/> wählt aus diesen Einträgen.</summary>
    public const string LocationType = "location";

    /// <summary>Objekttyp einer Firma; jedes Feld vom Typ <see cref="FieldType.Company"/> wählt aus diesen Einträgen.</summary>
    public const string CompanyType = "company";

    /// <summary>Objekttyp eines Kontakts; Felder für Personen wählen aus diesen Einträgen.</summary>
    public const string ContactType = "contact";

    /// <summary>Auswahllisten: Name → Werte in Anzeigereihenfolge.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> OptionSets { get; } = new Dictionary<string, IReadOnlyList<string>>
    {
        ["maritalStatus"] = ["single", "married", "partnership", "divorced", "widowed"],
        ["idDocumentKind"] = ["idCard", "passport", "driversLicense", "residencePermit"],
        ["accountKind"] = ["checking", "overnight", "fixedDeposit", "savingsBook", "joint", "business"],
        ["frequency"] = ["weekly", "fourWeekly", "monthly", "twoMonthly", "quarterly", "halfYearly", "yearly", "twoYearly", "once"],
        // Zeitspannen: gelesen mit Periods.Of
        ["noticePeriod"] =
        [
            "anytime", "days1", "days3", "weeks1", "weeks2", "weeks4", "months1", "weeks6", "months2", "months3", "months4",
            "months6", "months9", "months12", "months18", "months24",
        ],
        ["renewal"] = ["unlimited", "months1", "months3", "months6", "months12", "months24", "ends"],
        ["cardKind"] = ["visa", "mastercard", "amex", "girocard", "debit", "prepaid", "other"],
        ["loanDirection"] = ["iOwe", "owedToMe"],
        ["loanKind"] = ["mortgage", "installment", "car", "leasing", "private", "overdraft", "other"],
        ["insuranceKind"] =
        [
            "life", "termLife", "disability", "accident", "liability", "household", "building", "car", "health", "care",
            "dental", "legal", "travel", "petLiability", "funeral", "pension", "other",
        ],
        ["healthSystem"] = ["statutory", "private"],
        ["contractKind"] =
        [
            "electricity", "gas", "water", "districtHeating", "internet", "mobile", "landline", "streaming", "newspaper",
            "membership", "gym", "software", "rent", "leasing", "other",
        ],
        ["documentKind"] =
        [
            "birth", "marriage", "divorce", "will", "inheritanceContract", "healthcareProxy", "generalProxy", "careDirective",
            "livingWill", "landRegister", "vehicleTitle", "pensionNotice", "taxNotice", "certificate", "other",
        ],
        ["register"] = ["none", "testamentRegister", "provisionRegister"],
        ["propertyKind"] = ["house", "apartment", "land", "garage"],
        ["vehicleKind"] = ["car", "motorcycle", "camper", "trailer", "boat"],
        ["assetKind"] = ["jewelry", "art", "preciousMetal", "collection", "businessShare", "cash", "other"],
        ["onlineAccountKind"] = ["email", "social", "cloud", "messenger", "shop", "payment", "gaming", "other"],
        ["walletKind"] = ["hardware", "software", "exchange"],
        ["deviceKind"] = ["smartphone", "laptop", "tablet", "pc", "nas", "smartHome"],
        ["pmEmergency"] = ["emergencyKit", "emergencyContact", "familyAccount", "other"],
        ["contactRole"] =
        [
            "taxAdvisor", "notary", "lawyer", "employer", "gp", "specialist", "bankAdvisor", "insuranceBroker", "landlord",
            "propertyManager", "undertaker", "pastor", "friend", "other",
        ],
        ["industry"] = ["insurance", "bank", "insuranceBroker", "utility", "telecom", "retail", "authority", "other"],
        ["burialKind"] = ["earth", "cremation", "sea", "tree", "anonymous"],
        ["organDecision"] = ["yes", "no", "partial", "delegated"],
        ["employmentKind"] = ["employed", "civilServant", "selfEmployed", "retired"],
        ["pensionKind"] = ["statutory", "company", "riester", "ruerup", "civilService", "professional"],
        ["checklistPhase"] = ["first24h", "firstWeek", "firstMonth", "later"],
        ["checklistArea"] =
        [
            "aboutMe", "banking", "cards", "loans", "insurance", "contracts", "documents", "property", "digital", "passwordManager",
            "contacts", "wishes", "income",
        ],
        ["wish"] =
        [
            "close", "cancel", "takeOver", "keepRunning", "claim", "sell", "handOver", "keep", "delete", "memorialize",
            "reset", "backup",
        ],
    };

    /// <summary>
    /// Auswahllisten der Zusatztypen nur für myDocs (myDocs: Entscheidung 7), getrennt von <see cref="OptionSets"/>, weil
    /// myLife für jede Liste dort Texte in seinen Ressourcen verlangt.
    /// </summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> MyDocsOptionSets { get; } = new Dictionary<string, IReadOnlyList<string>>
    {
        ["purchaseKind"] = ["appliance", "furniture", "electronics", "tools", "bicycle", "other"],
        ["invoiceKind"] = ["craftsman", "householdService", "service", "purchase", "other"],
        ["medicalSpecialty"] =
        [
            "gp", "dentist", "ophthalmology", "orthopedics", "gynecology", "dermatology", "ent", "pediatrics", "internal",
            "psychotherapy", "physiotherapy", "hospital", "other",
        ],
        ["educationKind"] = ["school", "university", "vocational", "furtherEducation", "other"],
        ["techDeviceKind"] =
        [
            "tv", "audio", "smartSpeaker", "streaming", "console", "router", "networkDevice", "server", "pc", "laptop", "tablet",
            "smartphone", "printer", "smartHome", "camera", "other",
        ],
        ["connectionKind"] = ["lan", "wifi", "none"],
        ["networkKind"] = ["home", "guest", "iot", "vpn", "other"],
        ["installKind"] = ["dockerCompose", "docker", "package", "vm", "native", "other"],
        ["accessKind"] = ["reverseProxy", "portForwarding", "vpn", "lan", "other"],
    };

    /// <summary>
    /// Auswahllisten, die das Formular nach ihrem Text in der jeweiligen Sprache sortiert statt in der Reihenfolge oben.
    /// Lange Listen ohne natürliche Reihenfolge; Rhythmen, Fristen und Ähnliches bleiben geordnet.
    /// </summary>
    private static readonly HashSet<string> SortedByName = new(StringComparer.Ordinal) { "insuranceKind" };

    /// <summary>Ob <see cref="Options"/> im Formular alphabetisch erscheinen; „Sonstige“ (<c>other</c>) steht dann am Ende.</summary>
    public static bool IsSortedByName(string? set) => set is not null && SortedByName.Contains(set);

    /// <summary>Werte einer Auswahlliste, gemeinsam oder nur für myDocs; null, wenn es sie nicht gibt.</summary>
    public static IReadOnlyList<string>? Options(string? set) =>
        set is null ? null : OptionSets.TryGetValue(set, out var shared) ? shared : MyDocsOptionSets.GetValueOrDefault(set);

    /// <summary>
    /// Empfohlene Felder je Objekttyp (M3.3): was die Hinterbliebenen besonders brauchen. Mit den Pflichtfeldern und dem
    /// Wunsch ergeben sie die Vollständigkeit eines Eintrags.
    /// </summary>
    private static readonly Dictionary<string, string[]> RecommendedFields = new(StringComparer.Ordinal)
    {
        ["personal"] = ["birthDate", "address", "taxId", "pensionInsuranceNumber", "healthInsuranceNumber"],
        ["idDocument"] = ["number"],
        ["bankAccount"] = ["holder", "powerOfAttorney"],
        ["depot"] = ["depotNumber", "holder"],
        ["safeDeposit"] = ["boxNumber", "keyLocation"],
        ["card"] = ["issuer", "last4"],
        ["loan"] = ["contractNumber", "outstandingAmount"],
        ["insurance"] = ["policyNumber"],
        ["contract"] = ["customerNumber", "noticePeriod"],
        ["property"] = ["owners", "landRegistry"],
        ["vehicle"] = ["licensePlate", "titleLocation"],
        ["asset"] = ["storageLocation"],
        ["onlineAccount"] = ["username"],
        ["domain"] = ["registrar"],
        ["cryptoWallet"] = ["seedLocation"],
        ["device"] = ["unlockEntry"],
        ["passwordManager"] = ["pmEmergency", "instructions"],
        ["contact"] = ["phone"],
        ["company"] = ["phone"],
        ["funeral"] = ["burialKind"],
        ["organDonation"] = ["cardLocation"],
        ["pet"] = ["caretaker"],
        ["letter"] = ["recipients"],
        ["task"] = ["taskText"],
        ["employment"] = ["employer", "personnelNumber"],
        ["pension"] = ["contractNumber"],
        ["taxes"] = ["taxNumber"],
        ["purchase"] = ["retailer", "purchaseDate"],
        ["invoice"] = ["invoiceDate", "amount"],
        ["healthProvider"] = ["patient", "doctor"],
        ["medicalBill"] = ["invoiceDate", "amount"],
        ["taxYear"] = ["year", "filingDeadline"],
        ["correspondence"] = ["counterpart", "startedOn"],
        ["education"] = ["student", "institution", "startDate"],
        ["techDevice"] = ["makeModel", "installedAt"],
        ["network"] = ["subnet"],
        ["service"] = ["server", "ports", "installKind", "accessKind", "passwordManagerEntry"],
    };

    /// <summary>Bei diesen Typen gehört das Ablaufdatum zur Vollständigkeit (Ausweise, Karten).</summary>
    private static readonly HashSet<string> ExpiryRecommendedTypes = new(StringComparer.Ordinal) { "idDocument", "card" };

    public static IReadOnlyList<AreaDefinition> Areas { get; } =
    [
        new(0, "aboutMe") { Typical = [new("personal"), new("idDocument")] },
        new(1, "banking") { Typical = [new("bankAccount")] },
        new(2, "cards"),
        new(3, "loans"),
        new(4, "insurance") { Typical = [new("insurance", "insuranceKind", "health"), new("insurance", "insuranceKind", "liability")] },
        new(5, "contracts"),
        new(6, "documents")
        {
            Typical =
            [
                new("legalDocument", "documentKind", "birth"), new("legalDocument", "documentKind", "will"),
                new("legalDocument", "documentKind", "livingWill"), new("legalDocument", "documentKind", "healthcareProxy"),
            ],
        },
        new(7, "property"),
        new(8, "digital"),
        new(9, "passwordManager"),
        new(10, "contacts") { Typical = [new("contact")] },
        new(11, "wishes") { Typical = [new("funeral")] },
        new(ChecklistArea, "checklist") { Typical = [new("task")] },
        new(13, "income") { Typical = [new("pension")] },
        new(LocationArea, "locations"),
    ];

    public static IReadOnlyList<ObjectTypeDefinition> Types { get; } = [.. BuildTypes().Select(Recommend)];

    /// <summary>
    /// Bereiche der Zusatztypen nur für myDocs (myDocs: Entscheidungen 7, 76), getrennt von <see cref="Areas"/>, damit
    /// myLife sie nie sieht: Dort ist jeder Bereich auch ein Schlüssel der Verschlüsselung.
    /// </summary>
    public static IReadOnlyList<AreaDefinition> MyDocsAreas { get; } =
    [
        new(15, "purchases") { MyLifeRelevant = false },
        new(16, "health") { MyLifeRelevant = false },
        new(17, "tech") { MyLifeRelevant = false },
    ];

    /// <summary>Zusatztypen nur für myDocs (myDocs: Entscheidung 7); sie werden nie nach myLife übertragen.</summary>
    public static IReadOnlyList<ObjectTypeDefinition> MyDocsTypes { get; } = [.. BuildMyDocsTypes().Select(t => Recommend(t) with { MyLifeRelevant = false })];

    private static readonly Dictionary<string, ObjectTypeDefinition> ByKey = Types.ToDictionary(t => t.Key, StringComparer.Ordinal);

    public static ObjectTypeDefinition? Find(string? key) => key is not null && ByKey.TryGetValue(key, out var type) ? type : null;

    public static AreaDefinition? FindArea(int number) => Areas.FirstOrDefault(a => a.Number == number);

    public static IEnumerable<ObjectTypeDefinition> TypesIn(int area) => Types.Where(t => t.Area == area);

    /// <summary>Bereich zu einem Wert der Auswahlliste <c>checklistArea</c> (dem Schlüssel des Bereichs).</summary>
    public static int? AreaByKey(string? key) => Areas.FirstOrDefault(a => a.Key == key)?.Number;

    /// <summary>Gilt ein Bereich als Ablage für Objekte (0–13, seit M3.2 auch die Checkliste)?</summary>
    public static bool IsUsableArea(int area) => FindArea(area) is { IsAvailable: true };

    private static ObjectTypeDefinition Recommend(ObjectTypeDefinition type)
    {
        var recommended = RecommendedFields.GetValueOrDefault(type.Key) ?? [];
        return type with
        {
            Fields = [.. type.Fields.Select(f => recommended.Contains(f.Key) ? f with { Recommended = true } : f)],
            ExpiryRecommended = ExpiryRecommendedTypes.Contains(type.Key),
        };
    }

    private static FieldDefinition Text(string key, bool required = false) => new(key, FieldType.Text) { Required = required };

    private static FieldDefinition Long(string key, bool required = false) => new(key, FieldType.LongText) { Required = required };

    private static FieldDefinition Choice(string key, string optionSet, bool required = false) =>
        new(key, FieldType.Choice) { OptionSet = optionSet, Required = required };

    private static FieldDefinition Ref(string key, params string[] types) => new(key, FieldType.Reference) { ReferenceTypes = types };

    private static FieldDefinition Of(string key, FieldType type) => new(key, type);

    private static FieldDefinition Place(string key) => new(key, FieldType.Location);

    private static FieldDefinition Firm(string key, string? industry = null, bool required = false) =>
        new(key, FieldType.Company) { Industry = industry, Required = required };

    /// <summary>Name aus Einträgen dieser Arten, freier Text bleibt möglich.</summary>
    private static FieldDefinition Entry(string key, params string[] types) => new(key, FieldType.Entry) { ReferenceTypes = types };

    /// <summary>Eine Person: aus den Kontakten, die App bietet dazu die Personen des Haushalts an.</summary>
    private static FieldDefinition Person(string key) => Entry(key, ContactType);

    private static FieldCondition When(string field, params string[] values) => new(field, values);

    private static List<ObjectTypeDefinition> BuildTypes() =>
    [
        // Bereich 0 – Über mich
        new("profile", 0, [Text("lastName", true), Text("firstName")]) { Singleton = true },
        new("personal", 0,
        [
            Text("fullName", true), Text("birthName"), Of("birthDate", FieldType.Date), Text("birthPlace"), Long("address"),
            Choice("maritalStatus", "maritalStatus"), Text("nationality"), Text("religion"), Text("taxId"),
            Text("pensionInsuranceNumber"), Text("healthInsuranceNumber"),
        ]),
        new("idDocument", 0,
        [
            Choice("idDocumentKind", "idDocumentKind", true), Text("number"), Firm("authority", "authority"),
        ]) { HasExpiryLabel = true },

        // Bereich 1 – Bankkonten & Depots
        new("bankAccount", 1,
        [
            Firm("bank", "bank", true), Of("iban", FieldType.Iban) with { Recommended = true }, Of("bic", FieldType.Bic),
            Choice("accountKind", "accountKind"), Person("holder"), Person("coHolder"), Person("powerOfAttorney"),
            Of("poaBeyondDeath", FieldType.YesNo), Of("onlineBanking", FieldType.YesNo),
        ]) { Wishes = ["close", "takeOver", "keepRunning"] },
        new("depot", 1,
        [
            Firm("broker", "bank", true), Text("depotNumber"), Ref("settlementAccount", "bankAccount"), Person("holder"), Person("powerOfAttorney"),
            Of("approxValue", FieldType.Money), Of("valueDate", FieldType.Date),
        ]) { Wishes = ["sell", "takeOver", "keepRunning"] },
        new("safeDeposit", 1,
        [
            Firm("bank", "bank", true), Text("branch"), Text("boxNumber"), Place("keyLocation"), Text("authorizedPersons"), Long("contents"),
        ]) { Wishes = ["close", "takeOver"] },

        // Bereich 2 – Kreditkarten
        new("card", 2,
        [
            Choice("cardKind", "cardKind", true), Firm("issuer", "bank"), Person("cardholder"), Of("last4", FieldType.Last4) with { HasHint = true },
            Ref("referenceAccount", "bankAccount"), new("blockHotline", FieldType.Phone) { DefaultValue = "116 116" },
            Text("additionalCards"), Of("annualFee", FieldType.Money), Long("includedInsurances"),
        ])
        {
            Wishes = ["cancel", "keepRunning"], HasExpiryLabel = true,
            Payment = new("annualFee") { FixedFrequency = "yearly", AccountField = "referenceAccount" },
        },

        // Bereich 3 – Kredite & Darlehen
        new("loan", 3,
        [
            Choice("loanDirection", "loanDirection", true), Choice("loanKind", "loanKind"), Firm("counterparty", "bank", true), Text("contractNumber"),
            Person("borrower"), Of("originalAmount", FieldType.Money), Of("outstandingAmount", FieldType.Money), Of("outstandingDate", FieldType.Date),
            Of("installment", FieldType.Money), Choice("frequency", "frequency"), Of("interestRate", FieldType.Percent),
            Of("termUntil", FieldType.Date), Of("creditLifeInsurance", FieldType.YesNo),
            Ref("creditLifeInsuranceRef", "insurance") with { VisibleWhen = When("creditLifeInsurance", "true") },
            Ref("collateral", "property", "vehicle", "asset"), Ref("debitAccount", "bankAccount"),
        ])
        {
            Wishes = ["takeOver", "claim", "cancel"], HasExpiryLabel = true,
            Payment = new("installment") { FrequencyField = "frequency", AccountField = "debitAccount", When = When("loanDirection", "iOwe") },
        },

        // Bereich 4 – Versicherungen
        new("insurance", 4,
        [
            Choice("insuranceKind", "insuranceKind", true), Firm("insurer", "insurance", true), Text("policyNumber"), Person("policyholder"), Person("insuredPerson"),
            Text("beneficiaries"), Of("sumInsured", FieldType.Money), Of("premium", FieldType.Money), Choice("frequency", "frequency"),
            Of("startDate", FieldType.Date), Text("mainDueDate"), Choice("noticePeriod", "noticePeriod"), Ref("paymentAccount", "bankAccount"),
            Ref("broker", "contact", CompanyType), Text("deathNotificationPeriod") with { HasHint = true },
            Ref("vehicle", "vehicle") with { VisibleWhen = When("insuranceKind", "car") },
            Text("licensePlate") with { VisibleWhen = When("insuranceKind", "car") },
            Text("noClaimsClass") with { VisibleWhen = When("insuranceKind", "car") },
            Choice("healthSystem", "healthSystem") with { VisibleWhen = When("insuranceKind", "health", "care") },
            Text("insuredNumber") with { VisibleWhen = When("insuranceKind", "health", "care", "dental") },
            Of("disabilityPension", FieldType.Money) with { VisibleWhen = When("insuranceKind", "disability") },
            Ref("property", "property") with { VisibleWhen = When("insuranceKind", "household", "building") },
        ])
        {
            Wishes = ["claim", "cancel", "takeOver", "keepRunning"], HasExpiryLabel = true,
            Payment = new("premium") { FrequencyField = "frequency", AccountField = "paymentAccount" },
        },

        // Bereich 5 – Verträge & Abos
        new("contract", 5,
        [
            Choice("contractKind", "contractKind", true), Firm("provider", required: true), Text("customerNumber"), Text("contractNumber"), Person("holder"),
            Of("cost", FieldType.Money), Choice("frequency", "frequency"), Of("startDate", FieldType.Date),
            Of("debitFrom", FieldType.Date) with { HasHint = true }, Ref("paymentAccount", "bankAccount"),
            Choice("renewal", "renewal") with { HasHint = true }, Choice("noticePeriod", "noticePeriod"),
            Of("specialTerminationOnDeath", FieldType.YesNo),
            Ref("landlord", ContactType, CompanyType) with { VisibleWhen = When("contractKind", "rent") },
            Of("deposit", FieldType.Money) with { VisibleWhen = When("contractKind", "rent") },
            Ref("depositAccount", "bankAccount") with { VisibleWhen = When("contractKind", "rent") },
        ])
        {
            Wishes = ["cancel", "takeOver", "keepRunning"], HasExpiryLabel = true,
            Payment = new("cost") { FrequencyField = "frequency", AccountField = "paymentAccount" },
        },

        // Bereich 6 – Urkunden & Dokumente
        new("legalDocument", 6,
        [
            Choice("documentKind", "documentKind", true), Entry("issuer", CompanyType, ContactType), Text("number"), Of("issueDate", FieldType.Date), Text("copiesWith"),
            Text("authorizedPersons") with { VisibleWhen = When("documentKind", "healthcareProxy", "generalProxy", "careDirective") },
            Choice("register", "register"),
            Text("registrationNumber") with { VisibleWhen = When("register", "testamentRegister", "provisionRegister") },
        ]) { OriginalLocationRequired = true, HasExpiryLabel = true },

        // Bereich 7 – Immobilien, Fahrzeuge & Vermögen
        new("property", 7,
        [
            Choice("propertyKind", "propertyKind", true), Long("address", true), Text("owners"), Text("landRegistry"),
            Of("acquisitionYear", FieldType.Number), Of("approxValue", FieldType.Money), Ref("financing", "loan"), Ref("buildingInsurance", "insurance"),
            Of("rented", FieldType.YesNo), Entry("tenant", ContactType, CompanyType) with { VisibleWhen = When("rented", "true") },
            Of("rentIncome", FieldType.Money) with { VisibleWhen = When("rented", "true") },
            Ref("propertyManager", ContactType, CompanyType), Place("keyLocation"),
        ]) { Wishes = ["sell", "handOver", "keep"] },
        new("vehicle", 7,
        [
            Choice("vehicleKind", "vehicleKind", true), Text("makeModel", true), Text("licensePlate"), Text("vin"), Person("keeper"), Person("owner"),
            Place("titleLocation"), Ref("financing", "loan", "contract"), Ref("vehicleInsurance", "insurance"), Entry("spareKey", LocationType, ContactType), Ref("garage", ContactType, CompanyType),
        ]) { Wishes = ["sell", "handOver", "keep"] },
        new("asset", 7,
        [
            Choice("assetKind", "assetKind", true), Long("description"), Of("approxValue", FieldType.Money), Of("valueDate", FieldType.Date),
            Place("storageLocation"), Text("proof"),
        ]) { Wishes = ["sell", "handOver", "keep"] },

        // Bereich 8 – Digitaler Nachlass
        new("onlineAccount", 8,
        [
            Choice("onlineAccountKind", "onlineAccountKind", true), Firm("service", required: true), Text("username") with { HasHint = true },
            Text("passwordManagerEntry"), Entry("twoFactorDevice", "device"), Of("legacyContactSet", FieldType.YesNo),
        ]) { Wishes = ["delete", "memorialize", "handOver"] },
        new("domain", 8,
        [
            Text("domainName", true), Firm("registrar"), Text("customerNumber"), Text("contractNumber"),
        ]) { Wishes = ["cancel", "handOver", "keepRunning"], HasExpiryLabel = true },
        new("cryptoWallet", 8,
        [
            Choice("walletKind", "walletKind", true), Firm("provider"), Place("seedLocation") with { HasHint = true }, Of("approxValue", FieldType.Money),
        ]) { Wishes = ["handOver", "sell"] },
        new("device", 8,
        [
            Choice("deviceKind", "deviceKind", true), Text("deviceName", true), Text("unlockEntry"),
        ]) { Wishes = ["reset", "handOver", "backup"] },

        // Bereich 9 – Passwortmanager
        new("passwordManager", 9,
        [
            Text("product", true), Text("account"), Choice("pmEmergency", "pmEmergency"), Text("emergencyContacts"),
            Text("providerWaitingPeriod"), Place("masterPasswordLocation") with { HasHint = true }, Long("instructions"),
        ]),

        // Bereich 10 – Kontakte & Firmen
        new("contact", 10,
        [
            Choice("contactRole", "contactRole"), Text("name", true), Firm("company"), Of("phone", FieldType.Phone), Of("email", FieldType.Email),
            Long("address"), Of("notifyOnDeath", FieldType.YesNo),
        ]),

        // Firma (myDocs: Entscheidung 284): der Titel ist der Name, den Firmenfelder anderer Einträge übernehmen
        new(CompanyType, 10,
        [
            Choice("industry", "industry"), Of("phone", FieldType.Phone), Of("email", FieldType.Email), Of("website", FieldType.Url),
            Long("address"), Of("claimsPhone", FieldType.Phone) with { HasHint = true }, Of("customerPortal", FieldType.Url),
            Of("notifyOnDeath", FieldType.YesNo),
        ]),

        // Bereich 11 – Persönliche Wünsche
        new("funeral", 11,
        [
            Choice("burialKind", "burialKind"), Text("place"), Ref("funeralProvision", "contract", "insurance"), Long("ceremony"),
            Long("music"), Long("obituary"), Long("invitees"),
        ]),
        new("organDonation", 11,
        [
            Choice("organDecision", "organDecision", true), Person("decidedBy") with { VisibleWhen = When("organDecision", "delegated") },
            Place("cardLocation"), Of("registered", FieldType.YesNo),
        ]),
        new("pet", 11,
        [
            Text("petName", true), Text("species"), Ref("vet", ContactType, CompanyType), Person("caretaker"), Long("particulars"),
        ]),
        new("letter", 11,
        [
            Text("recipients") with { HasHint = true }, Long("letterText", true),
        ]),
        new("otherWish", 11,
        [
            Long("wishText", true),
        ]),

        // Bereich 12 – Checkliste für die Hinterbliebenen (M3.2): Aufgabe mit Phase und Regel für verknüpfte Einträge
        new("task", ChecklistArea,
        [
            Choice("checklistPhase", "checklistPhase", true), Long("taskText"), Person("responsible"),
            Choice("linkedArea", "checklistArea"), Choice("linkedWish", "wish") with { HasHint = true },
        ]),

        // Bereich 13 – Einkommen, Rente & Steuern
        new("employment", 13,
        [
            Ref("employer", ContactType, CompanyType), Text("personnelNumber"), Choice("employmentKind", "employmentKind"), Ref("salaryAccount", "bankAccount"),
        ]),
        new("pension", 13,
        [
            Choice("pensionKind", "pensionKind", true), Firm("provider"), Text("contractNumber"), Of("survivorBenefit", FieldType.YesNo),
        ]),
        new("taxes", 13,
        [
            Firm("taxOffice", "authority", true), Text("taxNumber"), Ref("taxAdvisor", ContactType, CompanyType), Place("recordsLocation"),
        ]),

        // Bereich 14 – Ablageorte (Entscheidung 143): der Titel ist der Name, den die Einträge übernehmen
        new(LocationType, LocationArea,
        [
            Long("locationDescription") with { HasHint = true }, Long("address"), Text("locationAccess") with { HasHint = true },
            Ref("locationContact", ContactType, CompanyType),
        ]),
    ];

    private static List<ObjectTypeDefinition> BuildMyDocsTypes() =>
    [
        // Bereich 15 – Anschaffungen & Rechnungen: ein Eintrag je Gegenstand, das Ablaufdatum ist das Ende der Garantie
        new("purchase", 15,
        [
            Choice("purchaseKind", "purchaseKind", true), Text("makeModel"), Text("serialNumber"), Firm("retailer", "retail"),
            Of("purchaseDate", FieldType.Date), Of("purchasePrice", FieldType.Money),
            Of("statutoryWarrantyUntil", FieldType.Date) with { HasHint = true }, Ref("paymentAccount", "bankAccount", "card"),
        ]) { HasExpiryLabel = true },
        new("invoice", 15,
        [
            Choice("invoiceKind", "invoiceKind", true), Firm("issuer", required: true), Of("invoiceDate", FieldType.Date), Of("amount", FieldType.Money),
            Of("laborCost", FieldType.Money) with { VisibleWhen = When("invoiceKind", "craftsman", "householdService"), HasHint = true },
            Of("paidOn", FieldType.Date), Ref("paymentAccount", "bankAccount", "card"),
            Of("taxRelevant", FieldType.YesNo), Of("taxYear", FieldType.Number) with { VisibleWhen = When("taxRelevant", "true") },
        ]),

        // Bereich 16 – Gesundheit: Arzt oder Behandlung je Person (Befunde als Dokumente), dazu einzelne Rechnungen
        new("healthProvider", 16,
        [
            Person("patient"), Choice("medicalSpecialty", "medicalSpecialty"), Ref("doctor", ContactType, CompanyType), Ref("healthInsurance", "insurance"),
            Long("treatment"),
        ]),
        new("medicalBill", 16,
        [
            Person("patient"), Ref("doctor", "healthProvider", ContactType, CompanyType), Of("invoiceDate", FieldType.Date), Of("amount", FieldType.Money),
            Of("paidOn", FieldType.Date), Ref("paymentAccount", "bankAccount", "card"),
            Ref("submittedTo", "insurance"), Of("submittedOn", FieldType.Date), Of("reimbursedAmount", FieldType.Money), Of("reimbursedOn", FieldType.Date),
            Of("taxRelevant", FieldType.YesNo), Of("taxYear", FieldType.Number) with { VisibleWhen = When("taxRelevant", "true") },
        ]),

        // Bereich 13 – ein Eintrag je Steuererklärung; die steuerlich relevanten Dokumente des Jahres zeigt myDocs von selbst
        new("taxYear", 13,
        [
            Of("year", FieldType.Number) with { Required = true }, Ref("taxRecord", "taxes"), Ref("taxAdvisor", ContactType, CompanyType),
            Of("filingDeadline", FieldType.Date) with { HasHint = true }, Of("filedOn", FieldType.Date), Of("assessmentDate", FieldType.Date),
            Of("objectionDeadline", FieldType.Date) with { HasHint = true }, Of("taxResult", FieldType.Money) with { HasHint = true },
        ]),

        // Bereich 6 – Korrespondenz je Angelegenheit, für Schreiben ohne passenden Eintrag; die Briefe hängen als Dokumente daran
        new("correspondence", 6,
        [
            Ref("counterpart", ContactType, CompanyType), Text("caseNumber") with { HasHint = true }, Of("startedOn", FieldType.Date),
            Ref("relatedEntry", "contract", "insurance", "loan", "bankAccount", "property", "vehicle", "taxes", "employment", "pension",
                "legalDocument", "purchase", "invoice"),
        ]),

        // Bereich 0 – Schule und Ausbildung je Person und Station; Zeugnisse und Bescheinigungen hängen als Dokumente daran
        new("education", 0,
        [
            Choice("educationKind", "educationKind", true), Person("student"), Ref("institution", ContactType, CompanyType),
            Of("startDate", FieldType.Date), Of("endDate", FieldType.Date), Text("qualification"),
        ]),

        // Bereich 17 – Technik & Netzwerk: ein Eintrag je Gerät mit Technik und Kauf (das Ablaufdatum ist das Ende der
        // Garantie wie bei der Anschaffung), dazu ein Eintrag je Netz; Zugangsdaten nur als Verweis auf den Passwortmanager
        new("techDevice", 17,
        [
            Choice("techDeviceKind", "techDeviceKind", true), Text("makeModel"), Text("serialNumber"), Text("installedAt") with { HasHint = true },
            Choice("connectionKind", "connectionKind"),
            Ref("network", "network") with { VisibleWhen = When("connectionKind", "lan", "wifi") },
            Text("hostname") with { VisibleWhen = When("connectionKind", "lan", "wifi") },
            Text("ipAddress") with { VisibleWhen = When("connectionKind", "lan", "wifi") },
            Text("macAddress") with { VisibleWhen = When("connectionKind", "lan", "wifi") },
            Text("operatingSystem"), Long("installedSoftware") with { HasHint = true }, Text("passwordManagerEntry") with { HasHint = true },
            Ref("manufacturerAccount", "onlineAccount"), Ref("emergencyDevice", "device") with { HasHint = true },
            Firm("retailer", "retail"), Of("purchaseDate", FieldType.Date), Of("purchasePrice", FieldType.Money),
            Of("statutoryWarrantyUntil", FieldType.Date) with { HasHint = true }, Ref("paymentAccount", "bankAccount", "card"),
        ]) { HasExpiryLabel = true },
        new("network", 17,
        [
            Choice("networkKind", "networkKind"), Ref("internetContract", "contract"), Ref("router", "techDevice"),
            Text("wifiName"), Text("passwordManagerEntry") with { HasHint = true }, Text("subnet") with { HasHint = true }, Text("gateway"),
            Text("dhcpRange"), Text("dnsServer"), Of("vlanId", FieldType.Number), Long("remoteAccess") with { HasHint = true },
        ]),

        // Service, den man selbst betreibt (myDocs: Entscheidung 305): wo er läuft, wie er eingerichtet und erreichbar ist;
        // Docker-Compose-Datei, Installation und Updates hängen als Dokumente daran
        new("service", 17,
        [
            Text("purpose") with { HasHint = true }, Ref("server", "techDevice"), Text("ports") with { HasHint = true },
            Choice("installKind", "installKind") with { HasHint = true }, Choice("accessKind", "accessKind"),
            Ref("reverseProxy", "service") with { VisibleWhen = When("accessKind", "reverseProxy"), HasHint = true },
            Text("serviceAddress") with { HasHint = true }, Ref("domain", "domain"), Text("initialLogin") with { HasHint = true },
            Ref("passwordManager", "passwordManager"), Text("passwordManagerEntry") with { HasHint = true },
        ]),
    ];
}
