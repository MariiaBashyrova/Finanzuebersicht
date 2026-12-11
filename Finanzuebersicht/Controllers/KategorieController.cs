
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Finanzuebersicht.Controllers;

[Authorize]
public class KategorieController : Controller
{
    private readonly FinanzDbContext _context;

    public KategorieController(FinanzDbContext context)
    {
        _context = context;
    }

    // GET: Kategorie
    public async Task<IActionResult> Index()
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var kategorien = await _context.Kategorien
            .Where(k => k.BenutzerId == benutzerId)
            .OrderBy(k => k.Typ)
            .ThenBy(k => k.Name)
            .ToListAsync();

        return View(kategorien);
    }
    // GET: Kategorie/Create
    [HttpGet]
    public IActionResult Create(Buchungstyp typ)
    {
        var kategorie = new Kategorie
        {
            Typ = typ
        };

        return View(kategorie);
    }
    // POST: Kategorie/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Name,Typ")] Kategorie kategorie)
    {
        if (!ModelState.IsValid)
        {
            return View(kategorie);
        }

        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        kategorie.BenutzerId = benutzerId;

        _context.Kategorien.Add(kategorie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Kategorie/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var kategorie = await _context.Kategorien
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (kategorie is null)
        {
            return NotFound();
        }

        return View(kategorie);
    }

    // POST: Kategorie/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Name")] Kategorie eingabe)
    {
        if (!ModelState.IsValid)
        {
            return View(eingabe);
        }

        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var kategorie = await _context.Kategorien
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (kategorie is null)
        {
            return NotFound();
        }

        kategorie.Name = eingabe.Name;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    // GET: Kategorie/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var benutzerId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (benutzerId is null)
        {
            return Challenge();
        }

        var kategorie = await _context.Kategorien
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (kategorie is null)
        {
            return NotFound();
        }

        return View(kategorie);
    }

    // POST: Kategorie/Delete/5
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

        var kategorie = await _context.Kategorien
            .FirstOrDefaultAsync(k =>
                k.Id == id &&
                k.BenutzerId == benutzerId);

        if (kategorie is null)
        {
            return NotFound();
        }
        // Prüfen, ob Buchungen mit dieser Kategorie existieren
        bool hatBuchungen = await _context.Buchungen
            .AnyAsync(b => b.KategorieId == id &&
                           b.BenutzerId == benutzerId);

        if (hatBuchungen)
        {
            TempData["Fehler"] =
                "Die Kategorie kann nicht gelöscht werden, da noch Buchungen zugeordnet sind.";

            return RedirectToAction(nameof(Index));
        }
        _context.Kategorien.Remove(kategorie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}

