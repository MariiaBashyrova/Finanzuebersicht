using System.Globalization;

namespace Finanzuebersicht.Models.ViewModels
{
    public class AuswertungIndexViewModel : KontoZeitraumFilterViewModel
    {
        // Einnahmen oder Ausgaben
        public Buchungstyp Typ { get; set; }

       

        // Auswertung
        public List<AuswertungKategorieViewModel> Kategorien { get; set; } = new();

        public decimal GesamtBetrag { get; set; }

        public decimal DurchschnittProTag { get; set; }

        public int AnzahlTage { get; set; }
    }
}