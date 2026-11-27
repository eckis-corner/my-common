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
