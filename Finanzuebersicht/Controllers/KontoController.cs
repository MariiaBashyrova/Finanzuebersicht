using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Controllers;

[Authorize]
public class KontoController : Controller
{
    private readonly FinanzDbContext _context;

    public KontoController(FinanzDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var konten = await _context.Konten
            .Where(k => k.BenutzerId == benutzerId)
            .ToListAsync();

        var buchungen = await _context.Buchungen
            .Where(b => b.BenutzerId == benutzerId)
            .Include(b => b.Kategorie)
            .ToListAsync();

        var ueberweisungen = await _context.Ueberweisungen
            .Where(u => u.BenutzerId == benutzerId)
            .ToListAsync();

        foreach (var konto in konten)
        {
            var einnahmen = buchungen
                .Where(b => b.KontoId == konto.Id
                    && b.Kategorie.Typ == Buchungstyp.Einnahme)
                .Sum(b => b.Betrag);

            var ausgaben = buchungen
                .Where(b => b.KontoId == konto.Id
                    && b.Kategorie.Typ == Buchungstyp.Ausgabe)
                .Sum(b => b.Betrag);

            var eingehendeUeberweisungen = ueberweisungen
                .Where(u => u.ZielkontoId == konto.Id)
                .Sum(u => u.Betrag);

            var ausgehendeUeberweisungen = ueberweisungen
                .Where(u => u.QuellkontoId == konto.Id)
                .Sum(u => u.Betrag);

            konto.AktuellerKontostand =
                konto.Anfangsstand
                + einnahmen
                - ausgaben
                + eingehendeUeberweisungen
                - ausgehendeUeberweisungen;
        }

        return View(konten);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    [Bind("Name,Bezeichnung,Anfangsstand")] Konto konto)
    {
        if (!ModelState.IsValid)
        {
            return View(konto);
        }

        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        konto.BenutzerId = benutzerId;

        _context.Konten.Add(konto);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var konto = await _context.Konten
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (konto is null)
        {
            return NotFound();
        }

        return View(konto);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
    int id,
    [Bind("Name,Bezeichnung,Anfangsstand")] Konto konto)
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var vorhandenesKonto = await _context.Konten
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (vorhandenesKonto is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(konto);
        }

        vorhandenesKonto.Name = konto.Name;
        vorhandenesKonto.Bezeichnung = konto.Bezeichnung;
        vorhandenesKonto.Anfangsstand = konto.Anfangsstand;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Konto/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var konto = await _context.Konten
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (konto is null)
        {
            return NotFound();
        }

        return View(konto);
    }

    // POST: Konto/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var konto = await _context.Konten
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (konto is null)
        {
            return NotFound();
        }

        _context.Konten.Remove(konto);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}