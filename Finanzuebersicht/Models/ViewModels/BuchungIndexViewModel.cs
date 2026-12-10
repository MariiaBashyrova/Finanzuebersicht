using System.Globalization;

namespace Finanzuebersicht.Models.ViewModels;

public class BuchungIndexViewModel : KontoZeitraumFilterViewModel
{
    // Buchungstyp
    public Buchungstyp Typ { get; set; }
     

    // Konto- und Kategorienfilter
    

    public List<int> AusgewaehlteKategorieIds { get; set; } = new();

    // Daten für die Ansicht
    public List<BuchungTagViewModel> Tage { get; set; } = new();

   

    public List<Kategorie> Kategorien { get; set; } = new();
    // Anzahl ausgewählter Konten und Kategorien
    

    public int AnzahlAusgewaehlteKategorien =>
        AusgewaehlteKategorieIds.Count;

    // Gesamtsumme
    public decimal GesamtSumme { get; set; }

   
}