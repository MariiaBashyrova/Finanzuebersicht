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

        var konten = await _context.Konten
            .Where(k => k.BenutzerId == benutzerId)
            .ToListAsync();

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
}