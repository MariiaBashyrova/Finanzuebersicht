
using System.Globalization;

namespace Finanzuebersicht.Models.ViewModels;

public class UeberweisungIndexViewModel
{
    public string ZeitraumTyp { get; set; } = "Monat";

    public int Jahr { get; set; } = DateTime.Today.Year;

    public int Monat { get; set; } = DateTime.Today.Month;

    public int Kalenderwoche { get; set; } =
        ISOWeek.GetWeekOfYear(DateTime.Today);

    public DateTime? VonDatum { get; set; }

    public DateTime? BisDatum { get; set; }

    public List<int> AusgewaehlteKontoIds { get; set; } = new();

    public List<Konto> Konten { get; set; } = new();

    public int AnzahlAusgewaehlteKonten =>
        AusgewaehlteKontoIds.Count;

    public bool AuswahlInitialisiert { get; set; }

    public List<Ueberweisung> Ueberweisungen { get; set; } = new();
}
