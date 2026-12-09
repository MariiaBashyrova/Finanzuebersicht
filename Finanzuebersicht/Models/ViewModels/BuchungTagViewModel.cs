namespace Finanzuebersicht.Models.ViewModels;

public class BuchungTagViewModel
{
    public DateTime Datum { get; set; }
    public List<Buchung> Buchungen { get; set; } = new List<Buchung>();
    public decimal TagesSumme { get; set; }
}
