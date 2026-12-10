namespace Finanzuebersicht.Models.ViewModels
{
    public class KontoAuswahlViewModel
    {
        public List<Konto> Konten { get; set; } = new();
        public List<int> AusgewaehlteKontoIds { get; set; } = new();
    }
}
