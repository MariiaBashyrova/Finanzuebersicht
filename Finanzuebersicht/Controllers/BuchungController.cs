using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Finanzuebersicht.Controllers;
[Authorize]
public class BuchungController : Controller
{
    private readonly FinanzDbContext _context;

    public BuchungController(FinanzDbContext context)
    {
        _context = context;
    }
    private (DateTime Start, DateTime Ende) ZeitraumBerechnen(
    BuchungIndexViewModel model)
    {
        switch (model.ZeitraumTyp)
        {
            case "Woche":
                {
                    if (model.Kalenderwoche < 1 ||
                        model.Kalenderwoche > 53 ||
                        model.Jahr < 1)
                    {
                        throw new ArgumentException(
                            "Ungültige Kalenderwoche.");
                    }

                    DateTime start = ISOWeek.ToDateTime(
                        model.Jahr,
                        model.Kalenderwoche,
                        DayOfWeek.Monday);

                    return (start, start.AddDays(7));
                }

            case "Monat":
                {
                    if (model.Monat < 1 || model.Monat > 12)
                    {
                        throw new ArgumentException(
                            "Ungültiger Monat.");
                    }

                    DateTime start = new DateTime(
                        model.Jahr,
                        model.Monat,
                        1);

                    return (start, start.AddMonths(1));
                }

            case "Jahr":
                {
                    DateTime start = new DateTime(
                        model.Jahr,
                        1,
                        1);

                    return (start, start.AddYears(1));
                }

            case "Zeitraum":
                {
                    // Falls noch keine Daten ausgewählt wurden
                    DateTime start = model.VonDatum?.Date
                        ?? DateTime.Today;

                    DateTime ende = model.BisDatum?.Date
                        ?? DateTime.Today;

                    if (start > ende)
                    {
                        throw new ArgumentException(
                            "Das Startdatum darf nicht nach dem Enddatum liegen.");
                    }

                    return (start, ende.AddDays(1));
                }

            default:
                throw new ArgumentException(
                    "Ungültiger Zeitraumtyp.");
        }
    }
    // GET: Buchung
    // GET: Buchung
    public async Task<IActionResult> Index(BuchungIndexViewModel filter)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        // Zeitraum berechnen
        (DateTime startDatum, DateTime endDatum) =
            ZeitraumBerechnen(filter);

        // Konten des aktuellen Benutzers laden
        var konten = await _context.Konten
            .Where(k => k.BenutzerId == benutzerId)
            .OrderBy(k => k.Name)
            .ToListAsync();

        // Kategorien des aktuellen Benutzers laden
        var kategorien = await _context.Kategorien
            .Where(k => k.BenutzerId == benutzerId
                     && k.Typ == filter.Typ)
            .OrderBy(k => k.Name)
            .ToListAsync();

        // Bei der ersten Seitenladung alle Konten und Kategorien auswählen
        if (!filter.AuswahlInitialisiert)
        {
            filter.AusgewaehlteKontoIds =
                konten.Select(k => k.Id).ToList();

            filter.AusgewaehlteKategorieIds =
                kategorien.Select(k => k.Id).ToList();
        }

        // Aktuelle Kontostände berechnen
        var buchungenAlle = await _context.Buchungen
            .Include(b => b.Kategorie)
            .Where(b => b.BenutzerId == benutzerId)
            .ToListAsync();

        var ueberweisungenAlle = await _context.Ueberweisungen
            .Where(u => u.BenutzerId == benutzerId)
            .ToListAsync();

        foreach (var konto in konten)
        {
            decimal einnahmen = buchungenAlle
                .Where(b => b.KontoId == konto.Id
                         && b.Kategorie?.Typ == Buchungstyp.Einnahme)
                .Sum(b => b.Betrag);

            decimal ausgaben = buchungenAlle
                .Where(b => b.KontoId == konto.Id
                         && b.Kategorie?.Typ == Buchungstyp.Ausgabe)
                .Sum(b => b.Betrag);

            decimal eingehendeUeberweisungen = ueberweisungenAlle
                .Where(u => u.ZielkontoId == konto.Id)
                .Sum(u => u.Betrag);

            decimal ausgehendeUeberweisungen = ueberweisungenAlle
                .Where(u => u.QuellkontoId == konto.Id)
                .Sum(u => u.Betrag);

            konto.AktuellerKontostand =
                konto.Anfangsstand
                + einnahmen
                - ausgaben
                + eingehendeUeberweisungen
                - ausgehendeUeberweisungen;
        }

        // Buchungen des aktuellen Benutzers laden
        var abfrage = _context.Buchungen
            .Include(b => b.Konto)
            .Include(b => b.Kategorie)
            .Where(b =>
                b.BenutzerId == benutzerId &&
                b.Kategorie!.Typ == filter.Typ &&
                b.Datum >= startDatum &&
                b.Datum < endDatum);

        // Konto filtern
        abfrage = abfrage.Where(b =>
            filter.AusgewaehlteKontoIds.Contains(b.KontoId));

        // Kategorie filtern
        abfrage = abfrage.Where(b =>
            filter.AusgewaehlteKategorieIds.Contains(
                b.KategorieId));

        var buchungen = await abfrage
            .OrderByDescending(b => b.Datum)
            .ToListAsync();

        // Nach Datum gruppieren
        var tage = buchungen
            .GroupBy(b => b.Datum.Date)
            .Select(gruppe => new BuchungTagViewModel
            {
                Datum = gruppe.Key,
                Buchungen = gruppe.ToList(),
                TagesSumme = gruppe.Sum(b => b.Betrag)
            })
            .ToList();

        // ViewModel vervollständigen
        filter.Tage = tage;
        filter.GesamtSumme = buchungen.Sum(b => b.Betrag);
        filter.Konten = konten;
        filter.Kategorien = kategorien;

        return View(filter);
    }

    // GET: Buchung/Create
    public async Task<IActionResult> Create(Buchungstyp typ)
    {
        if (!Enum.IsDefined(typeof(Buchungstyp), typ))
        {
            return BadRequest();
        }

        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var viewModel = new BuchungFormViewModel
        {
            Typ = typ,
            Datum = DateTime.Today
        };

        await FormularListenLaden(viewModel, benutzerId);

        return View("Form", viewModel);
    }

    // POST: Buchung/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        BuchungFormViewModel viewModel)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        bool kontoExistiert = await _context.Konten
            .AnyAsync(k => k.Id == viewModel.KontoId
                         && k.BenutzerId == benutzerId);

        bool kategorieExistiert = await _context.Kategorien
            .AnyAsync(k => k.Id == viewModel.KategorieId
                         && k.BenutzerId == benutzerId
                         && k.Typ == viewModel.Typ);

        if (!kontoExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.KontoId),
                "Bitte wählen Sie ein gültiges Konto.");
        }

        if (!kategorieExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.KategorieId),
                "Bitte wählen Sie eine gültige Kategorie.");
        }

        if (!ModelState.IsValid)
        {
            await FormularListenLaden(viewModel, benutzerId);
            return View("Form", viewModel);
        }

        var buchung = new Buchung
        {
            Betrag = viewModel.Betrag,
            Datum = viewModel.Datum,
            Beschreibung = viewModel.Beschreibung,
            KontoId = viewModel.KontoId,
            KategorieId = viewModel.KategorieId,
            BenutzerId = benutzerId
        };

        _context.Buchungen.Add(buchung);
        await _context.SaveChangesAsync();

        return RedirectToAction(
            nameof(Index),
            new { typ = viewModel.Typ });
    }
    private async Task FormularListenLaden(
    BuchungFormViewModel viewModel,
    string benutzerId)
    {
        viewModel.Konten = await _context.Konten
            .Where(k => k.BenutzerId == benutzerId)
            .OrderBy(k => k.Name)
            .Select(k => new SelectListItem
            {
                Value = k.Id.ToString(),
                Text = k.Name
            })
            .ToListAsync();

        viewModel.Kategorien = await _context.Kategorien
            .Where(k => k.BenutzerId == benutzerId
                     && k.Typ == viewModel.Typ)
            .OrderBy(k => k.Name)
            .Select(k => new SelectListItem
            {
                Value = k.Id.ToString(),
                Text = k.Name
            })
            .ToListAsync();
    }

    // GET: Buchung/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var buchung = await _context.Buchungen
            .Include(b => b.Kategorie)
            .FirstOrDefaultAsync(b =>
                b.Id == id &&
                b.BenutzerId == benutzerId);

        if (buchung == null)
        {
            return NotFound();
        }

        var viewModel = new BuchungFormViewModel
        {
            Id = buchung.Id,
            Typ = buchung.Kategorie!.Typ,
            Betrag = buchung.Betrag,
            Datum = buchung.Datum,
            Beschreibung = buchung.Beschreibung,
            KontoId = buchung.KontoId,
            KategorieId = buchung.KategorieId
        };

        await FormularListenLaden(viewModel, benutzerId);

        return View("Form", viewModel);
    }

    // POST: Buchung/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        BuchungFormViewModel viewModel)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var buchung = await _context.Buchungen
            .FirstOrDefaultAsync(b =>
                b.Id == viewModel.Id &&
                b.BenutzerId == benutzerId);

        if (buchung == null)
        {
            return NotFound();
        }

        bool kontoExistiert = await _context.Konten
            .AnyAsync(k => k.Id == viewModel.KontoId
                         && k.BenutzerId == benutzerId);

        bool kategorieExistiert = await _context.Kategorien
            .AnyAsync(k => k.Id == viewModel.KategorieId
                         && k.BenutzerId == benutzerId
                         && k.Typ == viewModel.Typ);

        if (!kontoExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.KontoId),
                "Bitte wählen Sie ein gültiges Konto.");
        }

        if (!kategorieExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.KategorieId),
                "Bitte wählen Sie eine gültige Kategorie.");
        }

        if (!ModelState.IsValid)
        {
            await FormularListenLaden(viewModel, benutzerId);
            return View("Form", viewModel);
        }

        buchung.Betrag = viewModel.Betrag;
        buchung.Datum = viewModel.Datum;
        buchung.Beschreibung = viewModel.Beschreibung;
        buchung.KontoId = viewModel.KontoId;
        buchung.KategorieId = viewModel.KategorieId;

        await _context.SaveChangesAsync();

        return RedirectToAction(
            nameof(Index),
            new { typ = viewModel.Typ });
    }
    // GET: Buchung/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var buchung = await _context.Buchungen
            .Include(b => b.Konto)
            .Include(b => b.Kategorie)
            .FirstOrDefaultAsync(b =>
                b.Id == id &&
                b.BenutzerId == benutzerId);

        if (buchung == null)
        {
            return NotFound();
        }

        return View(buchung);
    }
    // POST: Buchung/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var buchung = await _context.Buchungen
            .FirstOrDefaultAsync(b =>
                b.Id == id &&
                b.BenutzerId == benutzerId);

        if (buchung == null)
        {
            return NotFound();
        }

        Buchungstyp typ = await _context.Kategorien
            .Where(k => k.Id == buchung.KategorieId)
            .Select(k => k.Typ)
            .FirstAsync();

        _context.Buchungen.Remove(buchung);

        await _context.SaveChangesAsync();

        return RedirectToAction(
            nameof(Index),
            new { typ });
    }
}
