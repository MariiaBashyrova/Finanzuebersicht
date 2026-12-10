using System.Globalization;

namespace Finanzuebersicht.Models.ViewModels;

public class BuchungIndexViewModel
{
    // Buchungstyp
    public Buchungstyp Typ { get; set; }

    // Zeitraumfilter
    public string ZeitraumTyp { get; set; } = "Monat";

    public int Jahr { get; set; } = DateTime.Today.Year;

    public int Monat { get; set; } = DateTime.Today.Month;

    public int Kalenderwoche { get; set; } =
    ISOWeek.GetWeekOfYear(DateTime.Today);

    public DateTime? VonDatum { get; set; }

    public DateTime? BisDatum { get; set; }

    // Konto- und Kategorienfilter
    public List<int> AusgewaehlteKontoIds { get; set; } = new();

    public List<int> AusgewaehlteKategorieIds { get; set; } = new();

    // Daten für die Ansicht
    public List<BuchungTagViewModel> Tage { get; set; } = new();

    public List<Konto> Konten { get; set; } = new();

    public List<Kategorie> Kategorien { get; set; } = new();
    // Anzahl ausgewählter Konten und Kategorien
    public int AnzahlAusgewaehlteKonten =>
        AusgewaehlteKontoIds.Count;

    public int AnzahlAusgewaehlteKategorien =>
        AusgewaehlteKategorieIds.Count;

    // Gesamtsumme
    public decimal GesamtSumme { get; set; }

    public bool AuswahlInitialisiert { get; set; }
}