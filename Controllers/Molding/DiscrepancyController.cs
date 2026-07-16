using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IoT_Engineering_Dashboard.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IoT_Engineering_Dashboard.Models.Molding;

namespace IoT_Engineering_Dashboard.Controllers.Molding
{
    public class DiscrepancyController : Controller
    {
        private readonly MoldingDbContextParameters _context;

        public DiscrepancyController(
            MoldingDbContextParameters context)
        {
            _context = context;
        }

        // =====================================================
        // MAIN
        // =====================================================

        public IActionResult Discrepancy(
    string machineId,
    string type = "filltime",
    string source = "")
{
    ViewBag.MachineId = machineId ?? "";
    ViewBag.Type = type;
    ViewBag.Source = source;

    if (type == "tempzones")
    {
        return ProcessTemperatureDiscrepancy(machineId);
    }

    return ProcessFillTimeDiscrepancy(machineId);
}

        // =====================================================
        // FILL TIME DISCREPANCY
        // =====================================================

        private IActionResult ProcessFillTimeDiscrepancy(
            string machineId)
        {
            var result =
                new List<DiscrepancyGroupViewModel>();

            var query = _context.IoT_Nissei
                .AsNoTracking()
                .Where(x =>
                    x.fldMoldDataName != null &&
                    x.fldFillTime != null);

            // MACHINE FILTER
            if (!string.IsNullOrWhiteSpace(machineId))
            {
                var trimmed = machineId.Trim();

                query = query.Where(x =>
                    x.fldMachineID != null &&
                    x.fldMachineID.Trim() == trimmed);
            }

            var rawData = query
                .Select(x => new
                {
                    x.fldId,
                    x.fldShots,
                    x.fldFillTime,
                    x.fldMoldDataName,
                    x.fldDate,
                    x.fldTime
                })
                .ToList();

            // REMOVE DUPLICATES
            var cleanedData = rawData
                .GroupBy(x => new
                {
                    x.fldMoldDataName,
                    x.fldDate,
                    x.fldTime,
                    x.fldShots
                })
                .Select(g => g.First())
                .ToList();

            // GROUP BY MODEL
            var grouped = cleanedData
                .GroupBy(x => x.fldMoldDataName);

            foreach (var mold in grouped)
            {
                var ordered = mold
                    .Select(x => new
                    {
                        Row = x,

                        ParsedDate = DateTime.Parse(
                            x.fldDate.Replace("\"", "") + " " +
                            x.fldTime.Replace("\"", "")
                        ),

                        Shot = int.TryParse(
                            x.fldShots,
                            out var s)
                            ? s
                            : 0,

                        FillTime = decimal.TryParse(
                            x.fldFillTime,
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out var ft)
                            ? ft
                            : -1
                    })
                    .Where(x => x.FillTime >= 0)
                    .OrderBy(x => x.ParsedDate)
                    .ToList();

                // SPLIT PER PRODUCTION RUN
                var currentRun =
                    new List<dynamic>();

                foreach (var item in ordered)
                {
                    // SHOT RESET = NEW RUN
                    if (item.Shot == 1 &&
                        currentRun.Any())
                    {
                        ProcessFillTimeRun(
                            currentRun,
                            mold.Key,
                            result);

                        currentRun =
                            new List<dynamic>();
                    }

                    currentRun.Add(item);
                }

                // LAST RUN
                if (currentRun.Any())
                {
                    ProcessFillTimeRun(
                        currentRun,
                        mold.Key,
                        result);
                }
            }

            result = result
                .OrderByDescending(x => x.TotalErrors)
                .ToList();

            return View(
                "~/Views/Molding/Discrepancy.cshtml",
                result);
        }

        private void ProcessFillTimeRun(
            List<dynamic> run,
            string moldName,
            List<DiscrepancyGroupViewModel> result)
        {
            if (run.Count < 5)
                return;

            var baseline = run
                .Take(20)
                .Select(x =>
                    Math.Round(
                        (decimal)x.FillTime,
                        2))
                .ToList();

            if (!baseline.Any())
                return;

            // MODE
            var mean = baseline
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            var lower = mean * 0.9m;
            var upper = mean * 1.1m;

            var discrepancies = run
                .Where(x =>
                    x.FillTime < lower ||
                    x.FillTime > upper)
                .Select(x =>
                {
                    decimal deviation =
                        mean == 0
                        ? 0
                        : (((decimal)x.FillTime - mean)
                            / mean) * 100m;

                    return new DiscrepancyItemViewModel
                    {
                        Shot = x.Shot.ToString(),

                        Zone = "Fill Time",

                        Value = ((decimal)x.FillTime)
                            .ToString("0.00"),

                        Status = x.FillTime > upper
                            ? "HIGH"
                            : "LOW",

                        Deviation =
                            deviation.ToString("0.0") + "%"
                    };
                })
                .ToList();

            if (!discrepancies.Any())
                return;

            result.Add(
                new DiscrepancyGroupViewModel
                {
                    MoldName = moldName,

                    Mean = mean.ToString("0.00"),

                    TotalErrors =
                        discrepancies.Count,

                    StartDate =
                        ((DateTime)run.First().ParsedDate)
                        .ToString(
                            "yyyy/MM/dd hh:mm:ss tt"),

                    EndDate =
                        ((DateTime)run.Last().ParsedDate)
                        .ToString(
                            "yyyy/MM/dd hh:mm:ss tt"),

                    Items = discrepancies
                });
        }

        // =====================================================
        // TEMPERATURE ZONES DISCREPANCY
        // =====================================================

        private IActionResult ProcessTemperatureDiscrepancy(
            string machineId)
        {
            var result =
                new List<DiscrepancyGroupViewModel>();

            var standards = _context.TempZones
                .AsNoTracking()
                .ToList();

            var query = _context.IoT_Nissei
                .AsNoTracking()
                .Where(x =>
                    x.fldMoldDataName != null);

            // MACHINE FILTER
            if (!string.IsNullOrWhiteSpace(machineId))
            {
                query = query.Where(x =>
                    x.fldMachineID == machineId);
            }

            var rawData = query
                .Select(x => new
                {
                    x.fldId,
                    x.fldShots,
                    x.fldMachineID,
                    x.fldMoldDataName,

                    x.fldNozzle,
                    x.fldFront,
                    x.fldMiddle,
                    x.fldRear1,
                    x.fldRear2,
                    x.fldFeed,

                    x.fldDate,
                    x.fldTime
                })
                .ToList();

            // REMOVE DUPLICATES
            var cleanedData = rawData
                .GroupBy(x => new
                {
                    x.fldMoldDataName,
                    x.fldDate,
                    x.fldTime,
                    x.fldShots
                })
                .Select(g => g.First())
                .ToList();

            // GROUP BY MOLD
            var grouped = cleanedData
                .GroupBy(x => x.fldMoldDataName);

            foreach (var mold in grouped)
            {
                var ordered = mold
                    .Select(x => new
                    {
                        Row = x,

                        ParsedDate = DateTime.Parse(
                            x.fldDate.Replace("\"", "") +
                            " " +
                            x.fldTime.Replace("\"", "")
                        ),

                        Shot = int.TryParse(
                            x.fldShots,
                            out var s)
                            ? s
                            : 0
                    })
                    .OrderBy(x => x.ParsedDate)
                    .ToList();

                // SPLIT PER RUN
                var currentRun =
                    new List<dynamic>();

                foreach (var item in ordered)
                {
                    // SHOT RESET = NEW RUN
                    if (item.Shot == 1 &&
                        currentRun.Any())
                    {
                        ProcessTempRun(
                            currentRun,
                            mold.Key,
                            standards,
                            result);

                        currentRun =
                            new List<dynamic>();
                    }

                    currentRun.Add(item);
                }

                // LAST RUN
                if (currentRun.Any())
                {
                    ProcessTempRun(
                        currentRun,
                        mold.Key,
                        standards,
                        result);
                }
            }

            result = result
                .OrderByDescending(x => x.TotalErrors)
                .ToList();

            return View(
                "~/Views/Molding/Discrepancy.cshtml",
                result);
        }

        private void ProcessTempRun(
            List<dynamic> run,
            string moldName,
            List<Tempzones> standards,
            List<DiscrepancyGroupViewModel> result)
        {
            var discrepancies =
                new List<DiscrepancyItemViewModel>();

            foreach (var item in run)
            {
                var row = item.Row;

                var standard = standards
                    .FirstOrDefault(x =>
                        x.fldMachineID ==
                        row.fldMachineID);

                if (standard == null)
                    continue;

                // NOZZLE
                CheckTempZone(
                    discrepancies,
                    "Nozzle",
                    row.fldNozzle,
                    standard.fldNozzle);

                // FRONT
                CheckTempZone(
                    discrepancies,
                    "Front",
                    row.fldFront,
                    standard.fldFront);

                // MIDDLE
                CheckTempZone(
                    discrepancies,
                    "Middle",
                    row.fldMiddle,
                    standard.fldMiddle);

                // REAR1
                CheckTempZone(
                    discrepancies,
                    "Rear1",
                    row.fldRear1,
                    standard.fldRear1);

                // REAR2
                CheckTempZone(
                    discrepancies,
                    "Rear2",
                    row.fldRear2,
                    standard.fldRear2);

                // FEED
                CheckTempZone(
                    discrepancies,
                    "Feed",
                    row.fldFeed,
                    standard.fldFeed);
            }

            if (!discrepancies.Any())
                return;

            result.Add(
                new DiscrepancyGroupViewModel
                {
                    MoldName = moldName,

                    Mean = "20% Tolerance",

                    TotalErrors =
                        discrepancies.Count,

                    StartDate =
                        ((DateTime)run.First().ParsedDate)
                        .ToString(
                            "yyyy/MM/dd hh:mm:ss tt"),

                    EndDate =
                        ((DateTime)run.Last().ParsedDate)
                        .ToString(
                            "yyyy/MM/dd hh:mm:ss tt"),

                    Items = discrepancies
                });
        }

        // =====================================================
        // TEMP CHECKER
        // =====================================================

        private void CheckTempZone(
            List<DiscrepancyItemViewModel> items,
            string zone,
            string actualString,
            string standardString)
        {
            if (!decimal.TryParse(
                actualString,
                out decimal actual))
            {
                return;
            }

            if (!decimal.TryParse(
                standardString,
                out decimal standard))
            {
                return;
            }

            decimal lower = standard * 0.8m;
            decimal upper = standard * 1.2m;

            // INSIDE TOLERANCE
            if (actual >= lower &&
                actual <= upper)
            {
                return;
            }

            decimal deviation =
                standard == 0
                ? 0
                : ((actual - standard)
                    / standard) * 100m;

            items.Add(
                new DiscrepancyItemViewModel
                {
                    Shot = "-",

                    Zone = zone,

                    Value = actual.ToString("0.00"),

                    Status = actual > upper
                        ? "HIGH"
                        : "LOW",

                    Deviation =
                        deviation.ToString("0.0") + "%"
                });
        }

        // =====================================================
        // VIEW MODELS
        // =====================================================

        public class DiscrepancyGroupViewModel
        {
            public string MoldName { get; set; }

            public string Mean { get; set; }

            public int TotalErrors { get; set; }

            public string StartDate { get; set; }

            public string EndDate { get; set; }

            public List<DiscrepancyItemViewModel>
                Items { get; set; }
                = new();
        }

        public class DiscrepancyItemViewModel
        {
            public string Shot { get; set; }

            public string Zone { get; set; }

            public string Value { get; set; }

            public string Status { get; set; }

            public string Deviation { get; set; }
        }
    }
}