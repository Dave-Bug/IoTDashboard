using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.WhatsNew;

namespace IoT_Engineering_Dashboard.Controllers.WhatsNew
{
    public class WhatsNewController : Controller
    {
        private readonly WhatsNewDbContextParameters _db;

        public WhatsNewController(WhatsNewDbContextParameters db)
        {
            _db = db;
        }


        // ========================================
        // USER VIEW PAGE
        // URL: /WhatsNew
        // ========================================
        public async Task<IActionResult> WhatsNew()
        {
            try
            {
                var updates = await _db.WhatsNew
                    .Include(x => x.Details)
                    .OrderByDescending(x => x.fldDate)
                    .ToListAsync();

                return View(updates);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<WhatsNewModel>());
            }
        }


        // ========================================
        // GET LATEST UPDATE (Optional dashboard widget)
        // ========================================
        public async Task<IActionResult> GetLatest()
        {
            var latest = await _db.WhatsNew
                .Include(x => x.Details)
                .OrderByDescending(x => x.fldDate)
                .FirstOrDefaultAsync();

            if (latest == null)
                return Json(null);

            return Json(latest);
        }


        // ========================================
        // GET ALL UPDATES JSON (Optional API)
        // ========================================
        public async Task<IActionResult> GetAll()
        {
            var updates = await _db.WhatsNew
                .Include(x => x.Details)
                .OrderByDescending(x => x.fldDate)
                .ToListAsync();

            return Json(updates);
        }


        // ========================================
        // GET UPDATE DETAILS ONLY
        // ========================================
        public async Task<IActionResult> GetDetails(int id)
        {
            var details = await _db.WhatsNewDetails
                .Where(x => x.fldWhatsNewId == id)
                .ToListAsync();

            return Json(details);
        }

    }
}