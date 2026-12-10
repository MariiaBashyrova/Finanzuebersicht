using Finanzuebersicht.Models.ViewModels;
using System.Globalization;

namespace Finanzuebersicht.Services
{
    public class ZeitraumService
    {
        public (DateTime Start, DateTime Ende) Berechnen(
            KontoZeitraumFilterViewModel model)
        {
            switch (model.ZeitraumTyp)
            {
                case "Tag":
                    {
                        DateTime start = new DateTime(
                            model.Jahr, model.Monat, 1);

                        start = start.AddDays(DateTime.Today.Day - 1);

                        return (start, start.AddDays(1));
                    }

                case "Woche":
                    {
                        if (model.Kalenderwoche < 1 ||
                            model.Kalenderwoche >
                            ISOWeek.GetWeeksInYear(model.Jahr))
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
                        DateTime start = new DateTime(
                            model.Jahr, model.Monat, 1);

                        return (start, start.AddMonths(1));
                    }

                case "Jahr":
                    {
                        DateTime start = new DateTime(
                            model.Jahr, 1, 1);

                        return (start, start.AddYears(1));
                    }

                case "Zeitraum":
                    {
                        DateTime start =
                            model.VonDatum?.Date ?? DateTime.Today;

                        DateTime ende =
                            model.BisDatum?.Date ?? DateTime.Today;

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
    }
}