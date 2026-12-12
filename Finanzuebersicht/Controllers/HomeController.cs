using System.Diagnostics;
using System.Security.Claims;
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Finanzuebersicht.Models.ViewModels;
using Finanzuebersicht.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly FinanzDbContext _context;
        private readonly KontoService _kontoService;

        public HomeController(
            ILogger<HomeController> logger,
            FinanzDbContext context,
            KontoService kontoService)
        {
            _logger = logger;
            _context = context;
            _kontoService = kontoService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToPage(
                    "/Account/Login",
                    new { area = "Identity" });
            }

            string benutzerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;

            var viewModel = new DashboardViewModel();

            // Konten laden
            viewModel.Konten = await _context.Konten
                .Where(k => k.BenutzerId == benutzerId)
                .OrderBy(k => k.Name)
                .ToListAsync();

            // Aktuelle Kontostände berechnen
            await _kontoService.AktuelleKontostaendeBerechnenAsync(
                viewModel.Konten,
                benutzerId);

            // Gesamtguthaben berechnen
            viewModel.Gesamtguthaben = viewModel.Konten
                .Sum(k => k.AktuellerKontostand);

            // Aktuellen Monat bestimmen
            DateTime monatsanfang = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1);

            DateTime naechsterMonat = monatsanfang.AddMonths(1);

            // Einnahmen des aktuellen Monats
            viewModel.Einnahmen = await _context.Buchungen
                .Where(b =>
                    b.BenutzerId == benutzerId &&
                    b.Kategorie!.Typ == Buchungstyp.Einnahme &&
                    b.Datum >= monatsanfang &&
                    b.Datum < naechsterMonat)
                .SumAsync(b => b.Betrag);

            // Ausgaben des aktuellen Monats
            viewModel.Ausgaben = await _context.Buchungen
                .Where(b =>
                    b.BenutzerId == benutzerId &&
                    b.Kategorie!.Typ == Buchungstyp.Ausgabe &&
                    b.Datum >= monatsanfang &&
                    b.Datum < naechsterMonat)
                .SumAsync(b => b.Betrag);

            // Letzte fünf Buchungen laden
            viewModel.LetzteBuchungen = await _context.Buchungen
                .Where(b => b.BenutzerId == benutzerId)
                .Include(b => b.Konto)
                .Include(b => b.Kategorie)
                .OrderByDescending(b => b.Datum)
                .ThenByDescending(b => b.Id)
                .Take(5)
                .ToListAsync();

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}