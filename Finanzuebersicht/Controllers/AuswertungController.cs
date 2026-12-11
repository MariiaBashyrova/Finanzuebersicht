using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Models.ViewModels;
using Finanzuebersicht.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Controllers
{
    [Authorize]
    public class AuswertungController : Controller
    {
        private readonly FinanzDbContext _context;
        private readonly KontoService _kontoService;
        private readonly ZeitraumService _zeitraumService;

        public AuswertungController(FinanzDbContext context,
            KontoService kontoService,
            ZeitraumService zeitraumService)
        {
            _context = context;
            _kontoService = kontoService;
            _zeitraumService = zeitraumService;
        }

        public async Task<IActionResult> Index(AuswertungIndexViewModel filter)
        {
            string benutzerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;
            if (!Request.Query.ContainsKey("Typ"))
            {
                filter.Typ = Buchungstyp.Ausgabe;
            }
            // Konten des Benutzers laden
            filter.Konten = await _context.Konten
                .Where(k => k.BenutzerId == benutzerId)
                .OrderBy(k => k.Name)
                .ToListAsync();
            // Aktuelle Kontostände berechnen
            await _kontoService.AktuelleKontostaendeBerechnenAsync(
                filter.Konten,
                benutzerId);
            // Beim ersten Aufruf alle Konten auswählen
            if (!filter.AuswahlInitialisiert)
            {
                filter.AusgewaehlteKontoIds = filter.Konten
                    .Select(k => k.Id)
                    .ToList();
            }
            // Zeitraum bestimmen
            var (start, ende) = _zeitraumService.Berechnen(filter);

            // Buchungen des Benutzers laden
            var buchungen = await _context.Buchungen
                .Include(b => b.Kategorie)
                .Where(b =>
                    b.BenutzerId == benutzerId &&
                    b.Kategorie!.Typ == filter.Typ &&
                    b.Datum >= start &&
                    b.Datum < ende &&
                    filter.AusgewaehlteKontoIds.Contains(b.KontoId))
                .ToListAsync();

            // Buchungen nach Kategorien gruppieren
            filter.Kategorien = buchungen
                .GroupBy(b => b.KategorieId)
                .Select(gruppe => new AuswertungKategorieViewModel
                {
                    KategorieId = gruppe.Key,
                    KategorieName = gruppe.First().Kategorie!.Name,
                    Betrag = gruppe.Sum(b => b.Betrag)
                })
                .OrderByDescending(k => k.Betrag)
                .ToList();
            
            // Gesamtsumme berechnen
            filter.GesamtBetrag = filter.Kategorien
                .Sum(k => k.Betrag);

            // Prozentanteil jeder Kategorie berechnen
            foreach (var kategorie in filter.Kategorien)
            {
                kategorie.Prozent = filter.GesamtBetrag > 0
                    ? Math.Round(
                        kategorie.Betrag / filter.GesamtBetrag * 100, 1)
                    : 0;
            }

            filter.AnzahlTage = (ende - start).Days;
            filter.DurchschnittProTag = filter.AnzahlTage > 0
                ? Math.Round(filter.GesamtBetrag / filter.AnzahlTage, 2)
                : 0;
            return View(filter);
        }
    }
}