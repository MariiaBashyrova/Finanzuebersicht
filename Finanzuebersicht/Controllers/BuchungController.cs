using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Controllers;
[Authorize]
public class BuchungController : Controller
{
    private readonly FinanzDbContext _context;

    public BuchungController(FinanzDbContext context)
    {
        _context = context;
    }
    // GET: Buchung
    public async Task<IActionResult> Index(Buchungstyp typ)
    {
        string benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier)!;

        var buchungen = await _context.Buchungen
            .Include(b => b.Konto)
            .Include(b => b.Kategorie)
            .Where(b => b.BenutzerId == benutzerId && b.Kategorie.Typ == typ)
            .OrderByDescending(b => b.Datum)
            .ToListAsync();
        // Buchungen nach Datum gruppieren
        var tage = buchungen
            .GroupBy(b => b.Datum.Date)
            .Select(gruppe => new BuchungTagViewModel
            {
                Datum = gruppe.Key,
                Buchungen = gruppe.ToList(),
                TagesSumme = gruppe.Sum(b => b.Betrag)
            })
            .ToList();

        // ViewModel für die Seite erstellen
        var viewModel = new BuchungIndexViewModel
        {
            Typ = typ,
            Tage = tage,

            Konten = await _context.Konten
                .Where(k => k.BenutzerId == benutzerId)
                .OrderBy(k => k.Name)
                .ToListAsync(),

            Kategorien = await _context.Kategorien
                .Where(k => k.BenutzerId == benutzerId
                         && k.Typ == typ)
                .OrderBy(k => k.Name)
                .ToListAsync()
        };
        return View(viewModel);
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
