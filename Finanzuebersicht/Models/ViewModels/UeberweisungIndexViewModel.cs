
using System.Globalization;

namespace Finanzuebersicht.Models.ViewModels;

public class UeberweisungIndexViewModel : KontoZeitraumFilterViewModel
{
    
    public List<Ueberweisung> Ueberweisungen { get; set; } = new();
}
