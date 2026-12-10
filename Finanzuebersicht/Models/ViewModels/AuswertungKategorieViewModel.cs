namespace Finanzuebersicht.Models.ViewModels;

public class AuswertungKategorieViewModel
{
    public int KategorieId { get; set; }

    public string KategorieName { get; set; } = string.Empty;

    public decimal Betrag { get; set; }

    public decimal Prozent { get; set; }
}
