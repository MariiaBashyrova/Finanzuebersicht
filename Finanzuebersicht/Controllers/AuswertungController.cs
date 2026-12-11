using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Models.ViewModels;
using Finanzuebersicht.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Controllers;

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

        if (filter.Auswertungstyp == "Kontostand")
        {
            filter.DiagrammDarstellung = "Verlauf";
        }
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
        var intervalle = DiagrammIntervalleErstellen(
            start,
            ende,
            filter.DiagrammIntervall);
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
        filter.DiagrammBeschriftungen = intervalle
            .Select(i => i.Beschriftung)
            .ToList();

        filter.DiagrammWerte = intervalle
            .Select(i => buchungen
                .Where(b => b.Datum >= i.Start && b.Datum < i.Ende)
                .Sum(b => b.Betrag))
            .ToList();

        // Historische Kontostände berechnen
        filter.KontostandWerte = new List<decimal>();

        var ausgewaehlteKonten = filter.Konten
            .Where(k => filter.AusgewaehlteKontoIds.Contains(k.Id))
            .ToList();

        foreach (var intervall in intervalle)
        {
            await _kontoService.AktuelleKontostaendeBerechnenAsync(
                ausgewaehlteKonten,
                benutzerId,
                intervall.Start);

            filter.KontostandWerte.Add(
                ausgewaehlteKonten.Sum(k => k.AktuellerKontostand));
        }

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

    private List<(DateTime Start, DateTime Ende, string Beschriftung)>
    DiagrammIntervalleErstellen(
        DateTime start,
        DateTime ende,
        string intervall)
    {
        var intervalle = new List<(
            DateTime Start,
            DateTime Ende,
            string Beschriftung)>();

        DateTime aktuell = start;

        while (aktuell < ende)
        {
            DateTime naechstes;
            string beschriftung;

            switch (intervall)
            {
                case "Tage":
                    naechstes = aktuell.AddDays(1);
                    beschriftung = aktuell.ToString("dd.MM");
                    break;

                case "Wochen":
                    naechstes = aktuell.AddDays(7);
                    beschriftung = $"KW {System.Globalization.ISOWeek.GetWeekOfYear(aktuell)}";
                    break;

                case "Monate":
                    naechstes = aktuell.AddMonths(1);
                    beschriftung = aktuell.ToString("MMMM", new System.Globalization.CultureInfo("de-DE"));
                    break;

                case "Jahre":
                    naechstes = aktuell.AddYears(1);
                    beschriftung = aktuell.Year.ToString();
                    break;

                default:
                    throw new ArgumentException("Ungültiges Diagrammintervall.");
            }

            if (naechstes > ende)
                naechstes = ende;

            intervalle.Add((aktuell, naechstes, beschriftung));

            aktuell = naechstes;
        }

        return intervalle;
    }
}