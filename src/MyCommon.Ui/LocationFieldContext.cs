using MyCommon.Catalog;

namespace MyCommon.Ui;

/// <summary>Angaben für die Eingabe eines Ablageort-Felds, die jede App selbst gestaltet (Auswahl aus ihren Ablageorten).</summary>
public sealed record LocationFieldContext(FieldDefinition Field, string Label, bool Required, bool Error, string? ErrorText, string? HelperText);
