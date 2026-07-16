using System;
using System.Collections.Generic;
using System.Linq;
using IoT_Engineering_Dashboard.Data;
using Microsoft.AspNetCore.Mvc;

namespace IoT_Engineering_Dashboard.Controllers.Molding
{
    public class MoldDataController : Controller
    {
        private readonly MoldingDbContextParameters _context;

        public MoldDataController(MoldingDbContextParameters context)
        {
            _context = context;
        }

        public IActionResult MoldData(string machineId, string search, DateTime? fromDate, DateTime? toDate)
        {
            ViewBag.MachineId = machineId ?? "";
            ViewBag.Search = search ?? "";
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            if (string.IsNullOrEmpty(machineId))
                return View(new List<MoldDataViewModel>());

            var trimmedId = machineId.Trim();

            var data = _context.IoT_Nissei
                .Where(x =>
                    x.fldMachineID != null &&
                    x.fldMachineID.Trim() == trimmedId &&
                    x.fldMoldDataName != null)
                .ToList();

            // ✅ REMOVE DUPLICATES
            var cleanedData = data
                .GroupBy(x => new
                {
                    x.fldMoldDataName,
                    x.fldDate,
                    x.fldTime,
                    x.fldShots
                })
                .Select(g => g.First())
                .ToList();

            // ✅ APPLY DATE FILTER
            if (fromDate.HasValue || toDate.HasValue)
            {
                cleanedData = cleanedData
                    .Where(x =>
                    {
                        var dt = DateTime.Parse(
                            x.fldDate.Replace("\"", "") + " " +
                            x.fldTime.Replace("\"", "")
                        );

                        if (fromDate.HasValue && dt < fromDate.Value)
                            return false;

                        if (toDate.HasValue && dt > toDate.Value.AddDays(1))
                            return false;

                        return true;
                    })
                    .ToList();
            }

            var results = new List<MoldDataViewModel>();
            var grouped = cleanedData.GroupBy(x => x.fldMoldDataName);

            foreach (var g in grouped)
            {
                var ordered = g
                    .Select(x => new
                    {
                        ParsedDate = DateTime.Parse(
                            x.fldDate.Replace("\"", "") + " " +
                            x.fldTime.Replace("\"", "")
                        ),
                        Shot = int.TryParse(x.fldShots, out var s) ? s : 0
                    })
                    .OrderBy(x => x.ParsedDate)
                    .ToList();

                int currentMax = 0;
                DateTime? startDate = null;
                DateTime? lastDate = null;

                foreach (var item in ordered)
                {
                    if (item.Shot == 1)
                    {
                        if (currentMax > 0 && startDate != null && lastDate != null)
                        {
                            results.Add(new MoldDataViewModel
                            {
                                MoldName = g.Key,
                                Shots = currentMax,
                                StartDateRaw = startDate.Value,
                                FinishDateRaw = lastDate.Value
                            });
                        }
                        currentMax = item.Shot;
                        startDate = item.ParsedDate;
                    }

                    else
                    {
                        currentMax = Math.Max(currentMax, item.Shot);
                    }
                    lastDate = item.ParsedDate;
                }

                if (currentMax > 0 && startDate != null && lastDate != null)
                {
                    results.Add(new MoldDataViewModel
                    {
                        MoldName = g.Key,
                        Shots = currentMax,
                        StartDateRaw = startDate.Value,
                        FinishDateRaw = lastDate.Value
                    });
                }
            }

            var finalResult = results
                .OrderByDescending(x => x.FinishDateRaw)
                .Take(10)
                .ToList();

            // ✅ SEARCH
            if (!string.IsNullOrEmpty(search))
            {
                var filtered = finalResult
                    .Where(x => x.MoldName.ToLower().Contains(search.ToLower()))
                    .ToList();
                if (filtered.Any())
                    finalResult = filtered;
                else
                    ViewBag.Error = "No mold data found.";
            }

            var output = finalResult.Select(x =>
            {
                var duration = x.FinishDateRaw - x.StartDateRaw;
                var totalSeconds = duration.TotalSeconds;
                    var cycleTime = x.Shots > 0 ? totalSeconds / x.Shots : 0;
                    return new MoldDataViewModel{
                        MoldName = x.MoldName,
                        Shots = x.Shots,
                        StartDate = x.StartDateRaw.ToString("yyyy/MM/dd hh:mm:ss tt"),
                        FinishDate = x.FinishDateRaw.ToString("yyyy/MM/dd hh:mm:ss tt"),
                        Duration = duration.ToString(@"hh\:mm\:ss"),
                        // ✅ NEW FIELD
                        CycleTime = cycleTime.ToString("0.00") + " sec"};
                }).ToList();
            return View("~/Views/Molding/MoldData.cshtml", output);
        }

        // ✅ EXPORT ALL RAW DATA
        public IActionResult Export(string machineId, string search, DateTime? fromDate, DateTime? toDate)
        {
            if (string.IsNullOrEmpty(machineId))
                return Content("No machine selected");

            var trimmedId = machineId.Trim();

            var data = _context.IoT_Nissei
                .Where(x =>
                    x.fldMachineID != null &&
                    x.fldMachineID.Trim() == trimmedId &&
                    x.fldMoldDataName != null)
                .ToList();

            // ✅ REMOVE DUPLICATES
            var cleanedData = data
                .GroupBy(x => new
                {
                    x.fldMoldDataName,
                    x.fldDate,
                    x.fldTime,
                    x.fldShots
                })
                .Select(g => g.First())
                .ToList();

            // ✅ APPLY SEARCH FILTER
            if (!string.IsNullOrEmpty(search))
            {
                cleanedData = cleanedData
                    .Where(x => x.fldMoldDataName != null &&
                     x.fldMoldDataName.ToLower().Contains(search.ToLower()))
                    .ToList();
            }

            // ✅ APPLY DATE FILTER (🔥 MUST BE BEFORE CSV)
            if (fromDate.HasValue || toDate.HasValue)
            {
                cleanedData = cleanedData
                    .Where(x =>
                    {
                        var dt = DateTime.Parse(
                            x.fldDate.Replace("\"", "") + " " +
                            x.fldTime.Replace("\"", "")
                        );

                        if (fromDate.HasValue && dt < fromDate.Value)
                            return false;

                        if (toDate.HasValue && dt > toDate.Value.AddDays(1))
                            return false;

                        return true;
                    })
                    .ToList();
            }

            // ❗ HANDLE EMPTY RESULT (nice UX)
            if (!cleanedData.Any())
            {
                return Content("No data found for selected filters.");
            }

            // ✅ CSV HEADER
            var csv = string.Join(",", new[]
            {
                "fldId","fldDate","fldTime","fldShots","fldFillTime","fldInjLapTMPos",
                "fldInjectReady","fldVPChgover","fldSRWMostFWD","fldInjEndPos",
                "fldVPChgP","fldSRWMostFWDP","fldInjPeakP","fldInjLapPPos",
                "fldSectionAvgP","fldInjStartP","fldInjStroke","fldInjPLapPos",
                "fldPLastTm","fldMtgReady","fldSrwRotCount","fldMtgTrq",
                "fldMtgDecVSt","fldMtgStop","fldPrePackDstnc","fldPrePackAngle",
                "fldCycleTM","fldNozzle","fldFront","fldMiddle","fldRear1",
                "fldRear2","fldFeed","fldLot","fldCaseProdResult","fldRejectCode",
                "fldMoldCode","fldMoldDataName","fldMachineID"
            }) + "\n";

            // ✅ CSV BODY
            foreach (var row in cleanedData)
            {
                csv += string.Join(",", new[]
                {
                    row.fldId.ToString(),
                    Clean(row.fldDate),
                    Clean(row.fldTime),
                    Clean(row.fldShots),
                    Clean(row.fldFillTime),
                    Clean(row.fldInjLapTMPos),
                    Clean(row.fldInjectReady),
                    Clean(row.fldVPChgover),
                    Clean(row.fldSRWMostFWD),
                    Clean(row.fldInjEndPos),
                    Clean(row.fldVPChgP),
                    Clean(row.fldSRWMostFWDP),
                    Clean(row.fldInjPeakP),
                    Clean(row.fldInjLapPPos),
                    Clean(row.fldSectionAvgP),
                    Clean(row.fldInjStartP),
                    Clean(row.fldInjStroke),
                    Clean(row.fldInjPLapPos),
                    Clean(row.fldPLastTm),
                    Clean(row.fldMtgReady),
                    Clean(row.fldSrwRotCount),
                    Clean(row.fldMtgTrq),
                    Clean(row.fldMtgDecVSt),
                    Clean(row.fldMtgStop),
                    Clean(row.fldPrePackDstnc),
                    Clean(row.fldPrePackAngle),
                    Clean(row.fldCycleTM),
                    Clean(row.fldNozzle),
                    Clean(row.fldFront),
                    Clean(row.fldMiddle),
                    Clean(row.fldRear1),
                    Clean(row.fldRear2),
                    Clean(row.fldFeed),
                    Clean(row.fldLot),
                    Clean(row.fldCaseProdResult),
                    Clean(row.fldRejectCode),
                    Clean(row.fldMoldCode),
                    Clean(row.fldMoldDataName),
                    Clean(row.fldMachineID)
                }) + "\n";
            }
            return File(
                System.Text.Encoding.UTF8.GetBytes(csv),
                "text/csv",
                $"FullMoldData_{machineId}.csv"
            );
        }

        private string Clean(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";
            // remove quotes and wrap safely
            var cleaned = value.Replace("\"", "");
            if (cleaned.Contains(","))
                return $"\"{cleaned}\"";
            return cleaned;
        }

        // ✅ VIEW MODEL
        public class MoldDataViewModel
        {
            public string MoldName { get; set; }
            public int Shots { get; set; }

            public string CycleTime { get; set; } // ✅ NEW

            public string StartDate { get; set; }
            public string FinishDate { get; set; }
            public string Duration { get; set; } // ✅ NEW

            public DateTime StartDateRaw { get; set; }
            public DateTime FinishDateRaw { get; set; }
        }
    }
}