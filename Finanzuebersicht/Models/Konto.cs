using System.ComponentModel.DataAnnotations.Schema;

namespace Finanzuebersicht.Models
{
    public class Konto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Bezeichnung { get; set; } 
        public decimal Anfangsstand { get; set; } = 0m;
        public string BenutzerId { get; set; } = string.Empty;
        public Benutzer? Benutzer { get; set; }
        [NotMapped]
        public decimal AktuellerKontostand { get; set; }
    }
}
