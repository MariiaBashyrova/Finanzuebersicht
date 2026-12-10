
using Finanzuebersicht.Daten;
using Finanzuebersicht.Models;
using Microsoft.EntityFrameworkCore;

namespace Finanzuebersicht.Services
{
    public class KontoService
    {
        private readonly FinanzDbContext _context;

        public KontoService(FinanzDbContext context)
        {
            _context = context;
        }

        public async Task AktuelleKontostaendeBerechnenAsync(
            List<Konto> konten,
            string benutzerId)
        {
            // Alle Buchungen des Benutzers laden
            var buchungen = await _context.Buchungen
                .Include(b => b.Kategorie)
                .Where(b => b.BenutzerId == benutzerId)
                .ToListAsync();

            // Alle Überweisungen des Benutzers laden
            var ueberweisungen = await _context.Ueberweisungen
                .Where(u => u.BenutzerId == benutzerId)
                .ToListAsync();

            // Kontostand für jedes Konto berechnen
            foreach (var konto in konten)
            {
                decimal einnahmen = buchungen
                    .Where(b => b.KontoId == konto.Id
                             && b.Kategorie?.Typ == Buchungstyp.Einnahme)
                    .Sum(b => b.Betrag);

                decimal ausgaben = buchungen
                    .Where(b => b.KontoId == konto.Id
                             && b.Kategorie?.Typ == Buchungstyp.Ausgabe)
                    .Sum(b => b.Betrag);

                decimal eingehendeUeberweisungen = ueberweisungen
                    .Where(u => u.ZielkontoId == konto.Id)
                    .Sum(u => u.Betrag);

                decimal ausgehendeUeberweisungen = ueberweisungen
                    .Where(u => u.QuellkontoId == konto.Id)
                    .Sum(u => u.Betrag);

                konto.AktuellerKontostand =
                    konto.Anfangsstand
                    + einnahmen
                    - ausgaben
                    + eingehendeUeberweisungen
                    - ausgehendeUeberweisungen;
            }
        }
    }
}
