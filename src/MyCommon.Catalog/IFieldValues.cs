namespace MyCommon.Catalog;

/// <summary>
/// Feldwerte eines Objekts in kanonischer Form (<see cref="FieldValues"/>). Jede App hat ihr eigenes Objektmodell
/// (myLife: <c>VaultPayload</c>), Prüfung und Sichtbarkeit brauchen nur den Zugriff über den Feldschlüssel.
/// </summary>
public interface IFieldValues
{
    /// <summary>Wert des Felds oder eine leere Zeichenkette.</summary>
    string Get(string key);
}

/// <summary>Feldwerte, die sich bearbeiten lassen (Formulare in MyCommon.Ui).</summary>
public interface IEditableFieldValues : IFieldValues
{
    /// <summary>Setzt einen Wert in kanonischer Form; leere Werte entfernen das Feld.</summary>
    void Set(string key, string? value);
}
