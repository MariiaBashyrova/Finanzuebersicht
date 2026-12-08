
using Finanzuebersicht.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Finanzuebersicht.Daten;

public class FinanzDbContext : IdentityDbContext<Benutzer>
{
    public FinanzDbContext(
        DbContextOptions<FinanzDbContext> options)
        : base(options)
    {
    }

    public DbSet<Konto> Konten { get; set; }
    public DbSet<Kategorie> Kategorien { get; set; }
    public DbSet<Buchung> Buchungen { get; set; }
    public DbSet<Ueberweisung> Ueberweisungen { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        var geldKonverter = new ValueConverter<decimal, long>(
    betrag => (long)Math.Round(
        betrag * 100,
        MidpointRounding.AwayFromZero),
    cent => cent / 100m);

        modelBuilder.Entity<Konto>()
    .Property(k => k.Anfangsstand)
    .HasConversion(geldKonverter);

        modelBuilder.Entity<Buchung>()
            .Property(b => b.Betrag)
            .HasConversion(geldKonverter);

        modelBuilder.Entity<Ueberweisung>()
            .Property(u => u.Betrag)
            .HasConversion(geldKonverter);

        // Konto
        modelBuilder.Entity<Konto>()
            .Property(k => k.Name)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Konto>()
            .Property(k => k.Bezeichnung)
            .HasMaxLength(500);

        // Kategorie
        modelBuilder.Entity<Kategorie>()
            .Property(k => k.Name)
            .HasMaxLength(100)
            .IsRequired();

        modelBuilder.Entity<Kategorie>()
            .Property(k => k.Typ)
            .HasMaxLength(20)
            .IsRequired();

        modelBuilder.Entity<Kategorie>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Kategorien_Typ",
                "\"Typ\" IN (0, 1)"));

        // Buchung
        modelBuilder.Entity<Buchung>()
            .Property(b => b.Betrag)
            .IsRequired();

        modelBuilder.Entity<Buchung>()
            .ToTable(t => t.HasCheckConstraint(
                "CK_Buchungen_Betrag",
                "\"Betrag\" > 0"));

        // Ueberweisung
        modelBuilder.Entity<Ueberweisung>()
            .ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Ueberweisungen_Betrag",
                    "\"Betrag\" > 0");

                t.HasCheckConstraint(
                    "CK_Ueberweisungen_Konten",
                    "\"QuellkontoId\" <> \"ZielkontoId\"");
            });

        // Konto -> Benutzer
        modelBuilder.Entity<Konto>()
            .HasOne(k => k.Benutzer)
            .WithMany()
            .HasForeignKey(k => k.BenutzerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Kategorie -> Benutzer
        modelBuilder.Entity<Kategorie>()
            .HasOne(k => k.Benutzer)
            .WithMany()
            .HasForeignKey(k => k.BenutzerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Buchung -> Benutzer
        modelBuilder.Entity<Buchung>()
            .HasOne(b => b.Benutzer)
            .WithMany()
            .HasForeignKey(b => b.BenutzerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Buchung -> Konto
        modelBuilder.Entity<Buchung>()
            .HasOne(b => b.Konto)
            .WithMany()
            .HasForeignKey(b => b.KontoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Buchung -> Kategorie
        modelBuilder.Entity<Buchung>()
            .HasOne(b => b.Kategorie)
            .WithMany()
            .HasForeignKey(b => b.KategorieId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ueberweisung -> Benutzer
        modelBuilder.Entity<Ueberweisung>()
            .HasOne(u => u.Benutzer)
            .WithMany()
            .HasForeignKey(u => u.BenutzerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ueberweisung -> Quellkonto
        modelBuilder.Entity<Ueberweisung>()
            .HasOne(u => u.Quellkonto)
            .WithMany()
            .HasForeignKey(u => u.QuellkontoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ueberweisung -> Zielkonto
        modelBuilder.Entity<Ueberweisung>()
            .HasOne(u => u.Zielkonto)
            .WithMany()
            .HasForeignKey(u => u.ZielkontoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}