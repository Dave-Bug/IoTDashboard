using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IoT_Engineering_Dashboard.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IoT_Engineering_Dashboard.Controllers.Molding
{
    public class TrendController : Controller
    {
        private readonly MoldingDbContextParameters _context;

        public TrendController(MoldingDbContextParameters context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────
        // VIEW
        // ─────────────────────────────────────────
        public IActionResult Trend(string machineId)
        {
            ViewBag.MachineId = machineId ?? "";
            return View("~/Views/Molding/Trend.cshtml");
        }

        // ─────────────────────────────────────────
        // CLEAN DATA
        // ─────────────────────────────────────────
        private List<TrendDataModel> GetCleanedData(
            string machineId,
            int year,
            int month)
        {
            var query = _context.IoT_Nissei
                .AsNoTracking()
                .AsQueryable();

            // ✅ FILTER MACHINE
            if (!string.IsNullOrWhiteSpace(machineId))
            {
                var trimmed = machineId.Trim();

                query = query.Where(x =>
                    x.fldMachineID != null &&
                    x.fldMachineID.Trim() == trimmed);
            }

            // ✅ LOAD ONLY NEEDED FIELDS
            var raw = query
                .Where(x =>
                    x.fldDate != null &&
                    x.fldTime != null &&
                    x.fldShots != null)
                .Select(x => new
                {
                    x.fldDate,
                    x.fldTime,
                    x.fldShots
                })
                .ToList();

            // ✅ PARSE DATE + CLEAN
            var cleaned = raw
                .Select(x =>
                {
                    var combined =
                        $"{x.fldDate.Replace("\"", "")} " +
                        $"{x.fldTime.Replace("\"", "")}";

                    var ok = DateTime.TryParse(
                        combined,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out var parsedDate);

                    int.TryParse(x.fldShots, out var shots);

                    return new TrendDataModel
                    {
                        ParsedDate = parsedDate,
                        Shots = shots,
                        Valid = ok
                    };
                })
                .Where(x =>
                    x.Valid &&
                    x.ParsedDate.Year == year &&
                    x.ParsedDate.Month == month)
                // ✅ REMOVE DUPLICATES
                .GroupBy(x => new
                {
                    x.ParsedDate,
                    x.Shots
                })
                .Select(g => g.First())
                .OrderBy(x => x.ParsedDate)
                .ToList();

            return cleaned;
        }

        // ─────────────────────────────────────────
        // DAILY SHOTS
        // ─────────────────────────────────────────
        [HttpGet]
        public IActionResult GetDailyShots(
            string machineId,
            int? year,
            int? month)
        {
            var now = DateTime.Now;

            int targetYear = year ?? now.Year;
            int targetMonth = month ?? now.Month;

            int daysInMonth =
                DateTime.DaysInMonth(targetYear, targetMonth);

            var cleaned = GetCleanedData(
                machineId,
                targetYear,
                targetMonth);

            // ✅ GROUP BY DAY
            // USE MAX SHOTS OF THE DAY
            var grouped = cleaned
                .GroupBy(x => x.ParsedDate.Day)
                .ToDictionary(
                    g => g.Key,
                    g => g.Max(x => x.Shots)
                );

            var labels = new List<string>();
            var dailyShots = new List<int>();

            for (int day = 1; day <= daysInMonth; day++)
            {
                int total =
                    grouped.ContainsKey(day)
                    ? grouped[day]
                    : 0;

                labels.Add($"{targetMonth:D2}-{day:D2}");
                dailyShots.Add(total);
            }

            return Json(new
            {
                labels,
                dailyShots
            });
        }

        // ─────────────────────────────────────────
        // MONTHLY CUMULATIVE SHOTS
        // ─────────────────────────────────────────
        [HttpGet]
        public IActionResult GetMonthlyCumulativeShots(
            string machineId,
            int? year,
            int? month)
        {
            var now = DateTime.Now;

            int targetYear = year ?? now.Year;
            int targetMonth = month ?? now.Month;

            int daysInMonth =
                DateTime.DaysInMonth(targetYear, targetMonth);

            var cleaned = GetCleanedData(
                machineId,
                targetYear,
                targetMonth);

            // ✅ GROUP BY DAY
            // USE MAX SHOTS EACH DAY
            var grouped = cleaned
                .GroupBy(x => x.ParsedDate.Day)
                .ToDictionary(
                    g => g.Key,
                    g => g.Max(x => x.Shots)
                );

            var labels = new List<string>();
            var cumulativeShots = new List<int>();

            int runningTotal = 0;

            for (int day = 1; day <= daysInMonth; day++)
            {
                int dayShots =
                    grouped.ContainsKey(day)
                    ? grouped[day]
                    : 0;

                runningTotal += dayShots;

                labels.Add($"{targetMonth:D2}-{day:D2}");
                cumulativeShots.Add(runningTotal);
            }

            return Json(new
            {
                labels,
                cumulativeShots
            });
        }

        // ─────────────────────────────────────────
        // MODEL
        // ─────────────────────────────────────────
        public class TrendDataModel
        {
            public DateTime ParsedDate { get; set; }

            public int Shots { get; set; }

            public bool Valid { get; set; }
        }
    }
}