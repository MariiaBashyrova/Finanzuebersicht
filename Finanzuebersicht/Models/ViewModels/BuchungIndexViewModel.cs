namespace Finanzuebersicht.Models.ViewModels;

public class BuchungIndexViewModel
{
    public Buchungstyp Typ { get; set; }
    public List<BuchungTagViewModel> Tage { get; set; } = new List<BuchungTagViewModel>();
    public List<Kategorie> Kategorien { get; set; } = new List<Kategorie>();
    public List<Konto> Konten { get; set; } = new List<Konto>();
}
