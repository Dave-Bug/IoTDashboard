using Microsoft.AspNetCore.Mvc;
using IoT_Engineering_Dashboard.Models;
using IoT_Engineering_Dashboard.Models.Circuit;
using IoT_Engineering_Dashboard.Data;
using Microsoft.EntityFrameworkCore;

namespace IoT_Engineering_Dashboard.Controllers.Circuit
{
    public class HumisealController : Controller
    {

        private readonly CircuitDbContextParameters _db;
        public HumisealController(CircuitDbContextParameters db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string selectedMonth)
        {
            DateTime? start = null, end = null;

            if (!string.IsNullOrEmpty(selectedMonth) && DateTime.TryParseExact("01/" + selectedMonth, "dd/MM/yyy", null, System.Globalization.DateTimeStyles.None, out var parsed))
            {
                start = new DateTime(parsed.Year, parsed.Month, 1);
                end = start.Value.AddMonths(1).AddTicks(-1); // End of month
                ViewBag.SelectedMonth = selectedMonth;
            }

            var allLogs = await _db.IoT_ErrorLogs
                .OrderByDescending(x => x.fldId)
                .ToListAsync();

            var filteredLogs = allLogs
                .Where(x => (!start.HasValue || x.fldDowntime >= start) &&
                            (!end.HasValue || x.fldDowntime <= end))
                .OrderByDescending(x => x.fldId)
                .ToList();

            var error = new CircuitErrorCounter
            {
                TotalErrors = filteredLogs.Count(x => !string.IsNullOrEmpty(x.fldDeviceNo)),
                Count_MR9000 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9000") ?? false),
                Count_MR9001 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9001") ?? false),
                Count_MR9002 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9002") ?? false),
                Count_MR9003 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9003") ?? false),
                Count_MR9004 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9004") ?? false),
                Count_MR9005 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9005") ?? false),
                Count_MR9006 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9006") ?? false),
                Count_MR9010 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9010") ?? false),
                Count_MR9011 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9011") ?? false),
                Count_MR9012 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9012") ?? false),
                Count_MR9013 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9013") ?? false),
                Count_MR9014 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9014") ?? false),
                Count_MR9100 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9100") ?? false),
                Count_MR9101 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9101") ?? false),
                Count_MR9102 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9102") ?? false),
                Count_MR9103 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9103") ?? false),
                Count_MR9104 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9104") ?? false),
                Count_MR9200 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9200") ?? false),
                Count_MR9201 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9201") ?? false),
                Count_MR9300 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9300") ?? false),
                Count_MR9301 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9301") ?? false),
                Count_MR9302 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9302") ?? false),
                Count_MR9303 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9303") ?? false),
                Count_MR9400 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9400") ?? false),
                Count_MR9401 = filteredLogs.Count(x => x.fldDeviceNo?.Contains("MR9401") ?? false),
            };

            var currentRunning = await _db.IoT_CurrentRunningProgram
                .Where(x => x.fldId == 1)
                .Take(1)
                .ToListAsync();

            var viewModel = new CircuitModel
            {
                ErrorCounter = error,
                ErrorLogs = filteredLogs,
                CurrentRunning = currentRunning,
                StartDate = start?.ToString("yyyy-MM-dd"),
                EndDate = end?.ToString("yyyy-MM-dd")
            };

            return View("~/Views/Circuit/Index.cshtml", viewModel);
        }
    

        public IActionResult LiveMonitoring()
        {
            return View("~/Views/Circuit/HumisealCamera.cshtml");
        }
    }
}