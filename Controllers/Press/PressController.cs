using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models;
using IoT_Engineering_Dashboard.Models.Press;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IoT_Engineering_Dashboard.Controllers.Press
{
    public class PressController : Controller
    {
        private readonly PressDbContextParameters _db;
        public PressController(PressDbContextParameters db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string selectedMonth)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(selectedMonth) &&
                DateTime.TryParseExact("01/" + selectedMonth, "dd/MM/yyyy", null,
                    System.Globalization.DateTimeStyles.None, out var parsed))
            {
                start = new DateTime(parsed.Year, parsed.Month, 1);
                end = start.Value.AddMonths(1).AddTicks(-1);
                ViewBag.SelectedMonth = selectedMonth;
            }

            // 1. Get the newest 1000 records first (ordered by ID)
            var recentLogs = await _db.tbl_ErrorLog
                .OrderByDescending(x => x.fld_Id)
                .Take(1000)
                .ToListAsync();   // ← materialized here

            // 2. Filter in memory (safe because we already limited to 1000 rows)
            var filteredLogs = recentLogs
                .Where(x => DateTime.TryParse(x.fld_start, out var dt) &&
                            (!start.HasValue || dt >= start.Value) &&
                            (!end.HasValue || dt <= end.Value))
                .ToList();

            // 3. Count on the filtered result
            var errorCounter = new PressErrorCounter
            {
                TotalErrors = filteredLogs.Count(x => !string.IsNullOrEmpty(x.fld_error)),
                Count = filteredLogs.Count(x => x.fld_error?.Contains("COUNT", StringComparison.OrdinalIgnoreCase) ?? false),
                Emergency = filteredLogs.Count(x => x.fld_error?.Contains("EMERGENCY", StringComparison.OrdinalIgnoreCase) ?? false),
                FeedBar = filteredLogs.Count(x => x.fld_error?.Contains("FEED BAR", StringComparison.OrdinalIgnoreCase) ?? false),
                Motion = filteredLogs.Count(x => x.fld_error?.Contains("MOTION", StringComparison.OrdinalIgnoreCase) ?? false),
                OverRun = filteredLogs.Count(x => x.fld_error?.Contains("OVER RUN", StringComparison.OrdinalIgnoreCase) ?? false),
                Pusher = filteredLogs.Count(x => x.fld_error?.Contains("PUSHER", StringComparison.OrdinalIgnoreCase) ?? false),
                Sequencer = filteredLogs.Count(x => x.fld_error?.Contains("SEQUENCER", StringComparison.OrdinalIgnoreCase) ?? false),
            };

            var viewModel = new PressModel
            {
                ErrorCounter = errorCounter,
                ErrorLogs = filteredLogs,
                StartDate = start?.ToString("yyyy-MM-dd"),
                EndDate = end?.ToString("yyyy-MM-dd")
            };

            return View(viewModel);
        }
    }
}
