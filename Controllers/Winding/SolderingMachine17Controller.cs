using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.Winding;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IoT_Engineering_Dashboard.Controllers.Winding
{
    public class SolderingMachine17Controller : Controller
    {
        private readonly WindingDbContextParameters _db;

        public SolderingMachine17Controller(WindingDbContextParameters db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Refresh()
        {
            var data = _db.SolderMachine17
                .OrderByDescending(x => x.fldId)
                .FirstOrDefault();

            return PartialView("~/Views/Winding/SolderingMachine17/_SolderingMachine17Content.cshtml", data);
        }

        public IActionResult SolderingMachine17()
        {
            var data = _db.SolderMachine17
                          .OrderByDescending(x => x.fldDateRegistered)
                          .FirstOrDefault();

            return View("~/Views/Winding/SolderingMachine17.cshtml", data);
        }

        [HttpGet]
        public IActionResult LoadTab(string name)
        {
            var validTabs = new[] { "dashboard" };

            if (string.IsNullOrEmpty(name) || !validTabs.Contains(name.ToLower()))
                return NotFound();

            var data = _db.SolderMachine17
                          .OrderByDescending(x => x.fldId)
                          .FirstOrDefault();

            return PartialView($"~/Views/Winding/Tabs/{name}.cshtml", data);
        }
    }
}