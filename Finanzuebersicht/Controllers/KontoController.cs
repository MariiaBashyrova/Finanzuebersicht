using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Controllers;

[Authorize]
public class KontoController : Controller
{
    private readonly FinanzDbContext _context;
    private readonly KontoService _kontoService;

    public KontoController(
        FinanzDbContext context,
        KontoService kontoService)
    {
        _context = context;
        _kontoService = kontoService;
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

        await _kontoService.AktuelleKontostaendeBerechnenAsync(
         konten,
         benutzerId);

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
        // Prüfen, ob Buchungen mit dieser Kategorie existieren
        bool hatBuchungen = await _context.Buchungen
            .AnyAsync(b => b.KontoId == id &&
                           b.BenutzerId == benutzerId);
        bool hatUeberweisungen = await _context.Ueberweisungen
            .AnyAsync(u => (u.ZielkontoId == id || u.QuellkontoId == id) &&
                           u.BenutzerId == benutzerId);

        if (hatBuchungen || hatUeberweisungen)
        {
            TempData["Fehler"] =
                "Das Konto kann nicht gelöscht werden, da noch Buchungen oder Überweisungen zugeordnet sind.";

            return RedirectToAction(nameof(Index));
        }
        _context.Konten.Remove(konto);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}