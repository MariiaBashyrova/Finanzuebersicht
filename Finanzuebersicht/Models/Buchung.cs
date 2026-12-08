

namespace Finanzuebersicht.Models;

public class Buchung
{
    public int Id { get; set; }

    public decimal Betrag { get; set; }

    public DateTime Datum { get; set; }

    public string? Beschreibung { get; set; }

    public int KontoId { get; set; }

    public Konto Konto { get; set; } = null!;

    public int KategorieId { get; set; }

    public Kategorie Kategorie { get; set; } = null!;

    public string BenutzerId { get; set; } = string.Empty;

    public Benutzer Benutzer { get; set; } = null!;
}