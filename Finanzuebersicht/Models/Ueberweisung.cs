namespace Finanzuebersicht.Models;


    public class Ueberweisung
    {
        public int Id { get; set; }

        public decimal Betrag { get; set; }

        public DateTime Datum { get; set; }

        public string? Beschreibung { get; set; }

        public int QuellkontoId { get; set; }
        public Konto Quellkonto { get; set; } = null!;

        public int ZielkontoId { get; set; }
        public Konto Zielkonto { get; set; } = null!;

        public string BenutzerId { get; set; } = string.Empty;
        public Benutzer Benutzer { get; set; } = null!;
    }
