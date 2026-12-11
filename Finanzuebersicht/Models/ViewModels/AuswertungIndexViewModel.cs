using System.Globalization;

namespace Finanzuebersicht.Models.ViewModels
{
    public class AuswertungIndexViewModel : KontoZeitraumFilterViewModel
    {
        
        // Art der Auswertung
        public string Auswertungstyp { get; set; } = "Buchungen";
        // Einnahmen oder Ausgaben
        public Buchungstyp Typ { get; set; }

        public string DiagrammIntervall { get; set; } = "Monate";
        public string DiagrammDarstellung { get; set; } = "Kreis";
        // Auswertung
        public List<AuswertungKategorieViewModel> Kategorien { get; set; } = new();
        public List<int> AusgewaehlteKategorieIds { get; set; } = new();

        public bool KategorieAuswahlInitialisiert { get; set; }
        public decimal GesamtBetrag { get; set; }

        public decimal DurchschnittProTag { get; set; }

        public int AnzahlTage { get; set; }
        public List<string> DiagrammBeschriftungen { get; set; } = new();

        public List<decimal> DiagrammWerte { get; set; } = new();
        public List<decimal> KontostandWerte { get; set; } = new();
    }
}