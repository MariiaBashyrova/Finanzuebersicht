using Finanzuebersicht.Models;

namespace Finanzuebersicht.Models.ViewModels;

public class DashboardViewModel
{
    public decimal Gesamtguthaben { get; set; }

    public decimal Einnahmen { get; set; }

    public decimal Ausgaben { get; set; }

    public List<Konto> Konten { get; set; } = new();

    public List<Buchung> LetzteBuchungen { get; set; } = new();
}