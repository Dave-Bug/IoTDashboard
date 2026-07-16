using Microsoft.AspNetCore.Mvc;

namespace IoT_Engineering_Dashboard.Controllers.AirMonitoring
{
    public class AirMonitoringController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LoadTab(string name)
        {
            var validTabs = new[] { "airpressure", "airflow" };

            if (string.IsNullOrWhiteSpace(name) || !validTabs.Contains(name.ToLower()))
                return NotFound();

            return PartialView($"~/Views/AirMonitoring/Tabs/{name.ToLower()}.cshtml");
        }
    }
}
