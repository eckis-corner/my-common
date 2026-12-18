# my-common

Gemeinsame Bausteine von [myLife](https://github.com/eckis-corner/myLife) und [myDocs](https://github.com/eckis-corner/myDocs).

| Paket | Inhalt |
| --- | --- |
| **MyCommon.Catalog** | Bereiche, Objekttypen, Felder, Auswahllisten, Bedingungen, Zahlungen, Feldprüfungen (`FieldValues`) und die Texte dazu in Deutsch und Englisch (`CatalogTexts`, Quelle `catalog-texts.json`) |
| **MyCommon.Ui** | Theme mit Akzentfarbe je App (`EckisTheme`, `AppAccent`), Schrift Titillium Web unter `_content/MyCommon.Ui/fonts`, Texte und Datenblatt-Zeilen des Katalogs (`CatalogText`), Formular der Katalogfelder (`CatalogFields`). Einrichten mit `services.AddMyCommonUi()`. |

Ein myDocs-Objekt vom Typ `insurance` ist ein myLife-Objekt vom Typ `insurance`. Deshalb gilt für Typ-, Feld- und Auswahlschlüssel: **nur ergänzen, nie umbenennen.** Die Werte landen in den gespeicherten Daten beider Apps.

Gemeinsame Angaben, die nur eine App kennt (myLife: Wunsch, Ablageort des Originals, Wiedervorlage …; myDocs: Lebenszyklus, Zuständigkeit …), gehören nicht hierher. Jede App ergänzt sie um `CatalogFields` herum. Ablageort- und Firmenfelder (`FieldType.Location`, `FieldType.Company`) gestaltet die App über die Vorlage `LocationField`, weil jede App ihre Ablageorte und Firmen selbst führt; `LocationFieldContext.Field` sagt, welche Art gemeint ist, `FieldDefinition.Industry` die Branche, deren Firmen zuerst stehen.

## Einen Objekttyp oder ein Feld ergänzen

1. Eintrag in `src/MyCommon.Catalog/ObjectCatalog.cs`
2. Texte in `src/MyCommon.Catalog/catalog-texts.json` (Deutsch und Englisch, Schlüssel wie `Type_…`, `Field_…`, `Option_…`)
3. `dotnet test --solution MyCommon.slnx` prüft, dass alle Texte vorhanden sind
4. In myLife `python3 tools/resources.py` ausführen, damit die Texte in die Ressourcen der App übernommen werden

Ein Typ, den nur myDocs führt (Zusatztypen wie Anschaffung oder Arztrechnung), kommt nicht in `BuildTypes`, sondern in `BuildMyDocsTypes`, sein Bereich in `MyDocsAreas`. Beide tragen `MyLifeRelevant = false`. `Areas` und `Types` sind genau das, was myLife sieht: Dort ist jeder Bereich auch ein Schlüssel der Verschlüsselung, deshalb darf dort nichts nur für myDocs stehen. Ein gemeinsamer Typ verweist nie auf einen Zusatztyp (das prüft ein Test).

## Entwickeln

```bash
dotnet test --solution MyCommon.slnx
dotnet pack MyCommon.slnx -c Release -o artifacts
```

Liegt `my-common` neben `myLife` bzw. `myDocs` (alle unter `eckis-corner/`), nutzen die Apps den Quellcode direkt per `ProjectReference`. Sonst holen sie das Paket aus GitHub Packages (`https://nuget.pkg.github.com/eckis-corner/index.json`). GitHub Packages verlangt für NuGet auch bei öffentlichen Paketen eine Anmeldung, ein Token mit `read:packages` genügt.

## Veröffentlichen

Ein Tag `v*` (etwa `v0.1.0`) baut, testet und veröffentlicht die Pakete in GitHub Packages. Die Version kommt aus dem Tag.

## Lizenz

[GNU Affero General Public License v3.0](LICENSE)
