using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Finanzuebersicht.Models.ViewModels;

public class BuchungFormViewModel
{
    public int Id { get; set; }

    public Buchungstyp Typ { get; set; }

    [Required]
    [Range(0.01, 100000000)]
    public decimal Betrag { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime Datum { get; set; } = DateTime.Today;

    [StringLength(200)]
    public string? Beschreibung { get; set; }

    [Required]
    public int KontoId { get; set; }

    [Required]
    public int KategorieId { get; set; }

    public List<SelectListItem> Konten { get; set; } = new();

    public List<SelectListItem> Kategorien { get; set; } = new();
}