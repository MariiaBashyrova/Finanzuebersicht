using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Finanzuebersicht.Models.ViewModels
{
    public class UeberweisungFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [Range(0.01, 100000000)]
        public decimal Betrag { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Datum { get; set; } = DateTime.Today;

        [StringLength(200)]
        public string? Beschreibung { get; set; }

        [Required]
        public int QuellkontoId { get; set; }

        [Required]
        public int ZielkontoId { get; set; }

        public List<SelectListItem> Konten { get; set; } = new();
    }
}