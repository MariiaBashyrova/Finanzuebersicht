namespace Finanzuebersicht.Models;

public class Kategorie
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Buchungstyp Typ { get; set; }

    public string BenutzerId { get; set; } = string.Empty;

    public Benutzer Benutzer { get; set; } = null!;
}
