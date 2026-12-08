namespace Finanzuebersicht.Models
{
    public class Konto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Bezeichnung { get; set; } 
        public decimal Anfangsstand { get; set; }
        public string BenutzerId { get; set; } = string.Empty;
        public Benutzer Benutzer { get; set; } = null!;
    }
}
