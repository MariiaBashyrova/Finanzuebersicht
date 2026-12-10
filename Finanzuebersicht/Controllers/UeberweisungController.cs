using System.Globalization;
using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Models.ViewModels;
using Finanzuebersicht.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Controllers;

[Authorize]
public class UeberweisungController : Controller
{
    private readonly FinanzDbContext _context;
    private readonly KontoService _kontoService;

    public UeberweisungController(
        FinanzDbContext context,
        KontoService kontoService)
    {
        _context = context;
        _kontoService = kontoService;
    }

    // GET: Ueberweisung

    public async Task<IActionResult> Index(
        UeberweisungIndexViewModel filter)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        // Zeitraum bestimmen
        var (start, ende) = ZeitraumBerechnen(filter);

        // Konten des Benutzers laden
        filter.Konten = await _context.Konten
            .Where(k => k.BenutzerId == benutzerId)
            .OrderBy(k => k.Name)
            .ToListAsync();

        await _kontoService.AktuelleKontostaendeBerechnenAsync(
            filter.Konten, benutzerId);

        // Beim ersten Aufruf alle Konten auswählen
        if (!filter.AuswahlInitialisiert)
        {
            filter.AusgewaehlteKontoIds = filter.Konten
                .Select(k => k.Id)
                .ToList();
        }

        // Überweisungen des Benutzers laden
        var query = _context.Ueberweisungen
            .Include(u => u.Quellkonto)
            .Include(u => u.Zielkonto)
            .Where(u => u.BenutzerId == benutzerId)
            .Where(u => u.Datum >= start && u.Datum < ende);

        // Nach ausgewählten Konten filtern
        if (filter.AusgewaehlteKontoIds.Any())
        {
            query = query.Where(u =>
                filter.AusgewaehlteKontoIds.Contains(u.QuellkontoId) ||
                filter.AusgewaehlteKontoIds.Contains(u.ZielkontoId));
        }
        else
        {
            // Kein Konto ausgewählt: keine Überweisungen anzeigen
            query = query.Where(u => false);
        }

        filter.Ueberweisungen = await query
            .OrderByDescending(u => u.Datum)
            .ToListAsync();

        return View(filter);
    }

    private (DateTime Start, DateTime Ende) ZeitraumBerechnen(
        UeberweisungIndexViewModel model)
    {
        switch (model.ZeitraumTyp)
        {
            case "Woche":
                {
                    if (model.Jahr < 1 ||
                        model.Kalenderwoche < 1 ||
                        model.Kalenderwoche > ISOWeek.GetWeeksInYear(model.Jahr))
                    {
                        throw new ArgumentException("Ungültige Kalenderwoche.");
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
                        throw new ArgumentException("Ungültiger Monat.");

                    DateTime start = new DateTime(model.Jahr, model.Monat, 1);

                    return (start, start.AddMonths(1));
                }

            case "Jahr":
                {
                    DateTime start = new DateTime(model.Jahr, 1, 1);

                    return (start, start.AddYears(1));
                }

            case "Zeitraum":
                {
                    DateTime start = model.VonDatum?.Date ?? DateTime.Today;
                    DateTime ende = model.BisDatum?.Date ?? DateTime.Today;

                    if (start > ende)
                    {
                        throw new ArgumentException(
                            "Das Startdatum darf nicht nach dem Enddatum liegen.");
                    }

                    return (start, ende.AddDays(1));
                }

            default:
                throw new ArgumentException("Ungültiger Zeitraumtyp.");
        }
    }


    private async Task FormularListenLaden(
    UeberweisungFormViewModel viewModel,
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
    }
    // GET: Ueberweisung/Create
    public async Task<IActionResult> Create()
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var viewModel = new UeberweisungFormViewModel
        {
            Datum = DateTime.Today
        };

        await FormularListenLaden(viewModel, benutzerId);

        return View("Form", viewModel);
    }

    // POST: Ueberweisung/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        UeberweisungFormViewModel viewModel)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        bool quellkontoExistiert = await _context.Konten
            .AnyAsync(k => k.Id == viewModel.QuellkontoId
                         && k.BenutzerId == benutzerId);

        bool zielkontoExistiert = await _context.Konten
            .AnyAsync(k => k.Id == viewModel.ZielkontoId
                         && k.BenutzerId == benutzerId);

        if (!quellkontoExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.QuellkontoId),
                "Bitte wählen Sie ein gültiges Quellkonto.");
        }

        if (!zielkontoExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.ZielkontoId),
                "Bitte wählen Sie ein gültiges Zielkonto.");
        }

        if (viewModel.QuellkontoId == viewModel.ZielkontoId)
        {
            ModelState.AddModelError(
                nameof(viewModel.ZielkontoId),
                "Quellkonto und Zielkonto müssen unterschiedlich sein.");
        }

        if (!ModelState.IsValid)
        {
            await FormularListenLaden(viewModel, benutzerId);
            return View("Form", viewModel);
        }

        var ueberweisung = new Ueberweisung
        {
            Betrag = viewModel.Betrag,
            Datum = viewModel.Datum,
            Beschreibung = viewModel.Beschreibung,
            QuellkontoId = viewModel.QuellkontoId,
            ZielkontoId = viewModel.ZielkontoId,
            BenutzerId = benutzerId
        };

        _context.Ueberweisungen.Add(ueberweisung);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    // GET: Ueberweisung/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var ueberweisung = await _context.Ueberweisungen
            .FirstOrDefaultAsync(u =>
                u.Id == id &&
                u.BenutzerId == benutzerId);

        if (ueberweisung == null)
        {
            return NotFound();
        }

        var viewModel = new UeberweisungFormViewModel
        {
            Id = ueberweisung.Id,
            Betrag = ueberweisung.Betrag,
            Datum = ueberweisung.Datum,
            Beschreibung = ueberweisung.Beschreibung,
            QuellkontoId = ueberweisung.QuellkontoId,
            ZielkontoId = ueberweisung.ZielkontoId
        };

        await FormularListenLaden(viewModel, benutzerId);

        return View("Form", viewModel);
    }

    // POST: Ueberweisung/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        UeberweisungFormViewModel viewModel)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var ueberweisung = await _context.Ueberweisungen
            .FirstOrDefaultAsync(u =>
                u.Id == viewModel.Id &&
                u.BenutzerId == benutzerId);

        if (ueberweisung == null)
        {
            return NotFound();
        }

        bool quellkontoExistiert = await _context.Konten
            .AnyAsync(k => k.Id == viewModel.QuellkontoId
                         && k.BenutzerId == benutzerId);

        bool zielkontoExistiert = await _context.Konten
            .AnyAsync(k => k.Id == viewModel.ZielkontoId
                         && k.BenutzerId == benutzerId);

        if (!quellkontoExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.QuellkontoId),
                "Bitte wählen Sie ein gültiges Quellkonto.");
        }

        if (!zielkontoExistiert)
        {
            ModelState.AddModelError(
                nameof(viewModel.ZielkontoId),
                "Bitte wählen Sie ein gültiges Zielkonto.");
        }

        if (viewModel.QuellkontoId == viewModel.ZielkontoId)
        {
            ModelState.AddModelError(
                nameof(viewModel.ZielkontoId),
                "Quellkonto und Zielkonto müssen unterschiedlich sein.");
        }

        if (!ModelState.IsValid)
        {
            await FormularListenLaden(viewModel, benutzerId);
            return View("Form", viewModel);
        }

        ueberweisung.Betrag = viewModel.Betrag;
        ueberweisung.Datum = viewModel.Datum;
        ueberweisung.Beschreibung = viewModel.Beschreibung;
        ueberweisung.QuellkontoId = viewModel.QuellkontoId;
        ueberweisung.ZielkontoId = viewModel.ZielkontoId;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Ueberweisung/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var ueberweisung = await _context.Ueberweisungen
            .Include(u => u.Quellkonto)
            .Include(u => u.Zielkonto)
            .FirstOrDefaultAsync(u =>
                u.Id == id &&
                u.BenutzerId == benutzerId);

        if (ueberweisung == null)
        {
            return NotFound();
        }

        return View(ueberweisung);
    }

    // POST: Ueberweisung/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var ueberweisung = await _context.Ueberweisungen
            .FirstOrDefaultAsync(u =>
                u.Id == id &&
                u.BenutzerId == benutzerId);

        if (ueberweisung == null)
        {
            return NotFound();
        }

        _context.Ueberweisungen.Remove(ueberweisung);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}