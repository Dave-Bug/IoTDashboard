using IoT_Engineering_Dashboard.Data;
using Microsoft.AspNetCore.Mvc;

namespace IoT_Engineering_Dashboard.Controllers.TemperatureandHumidityMonitoring
{
    public class TempandHumidityDashboardController : Controller
    {
        private readonly TemperatureandHumidityMonitoringDbContextParameters _context;

        public TempandHumidityDashboardController(
            TemperatureandHumidityMonitoringDbContextParameters context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            // BUILDING 2 FLOOR 1
            var b2Devices = _context.TempMonitor
                .Where(x =>
                    x.fldDevice != null &&
                    x.fldDevice.StartsWith("TH-B2-F1-"))
                .Select(x => x.fldDevice)
                .Distinct()
                .Count();

            var b2AcuOn = _context.AcuRelay
                .Where(x =>
                    x.fldDevice != null &&
                    x.fldDevice.StartsWith("AC 1-"))
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).First())
                .Count(x => x.fldFan == 1);

            // BUILDING 3 FLOOR 2
            var b3Devices = _context.TempMonitor
                .Where(x =>
                    x.fldDevice != null &&
                    x.fldDevice.StartsWith("TH-B3-F2-"))
                .Select(x => x.fldDevice)
                .Distinct()
                .Count();

            var b3PacOn = _context.AcuRelay
                .Where(x =>
                    x.fldDevice != null &&
                    (
                        x.fldDevice.StartsWith("PAC2-") ||
                        x.fldDevice.StartsWith("PAC3-")
                    ))
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).First())
                .Count(x => x.fldFan == 1);

            // VIEWBAG
            ViewBag.B2F1Devices = b2Devices;
            ViewBag.B2F1AcuOn = b2AcuOn;

            ViewBag.B3F2Devices = b3Devices;
            ViewBag.B3F2PacOn = b3PacOn;

            return View("~/Views/TemperatureandHumidityMonitoring/Dashboard.cshtml");
        }
    }
}