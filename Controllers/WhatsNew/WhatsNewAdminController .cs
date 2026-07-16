using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.WhatsNew;

namespace IoT_Engineering_Dashboard.Controllers.WhatsNew
{
    public class WhatsNewAdminController : Controller
    {
        private readonly WhatsNewDbContextParameters _db;

        public WhatsNewAdminController(WhatsNewDbContextParameters db)
        {
            _db = db;
        }

        // ================================
        // ADMIN PAGE VIEW
        // URL: /WhatsNewAdmin
        // ================================
        public async Task<IActionResult> Admin()
        {
            var updates = await _db.WhatsNew
                .Include(x => x.Details)
                .OrderByDescending(x => x.fldDate)
                .ToListAsync();

            return View(updates);
        }


        // =====================================
        // PUBLISH UPDATE (FIXED DATE SUPPORT)
        // =====================================
        [HttpPost]
        public async Task<IActionResult> Publish(
            string fldVersion,
            DateTime fldDate, // ✅ RECEIVE PICKED DATE
            string fldTag,
            string fldTitle,
            string fldDescription,
            List<string> DetailBullets)
        {
            try
            {
                var update = new WhatsNewModel
                {
                    fldVersion = fldVersion,
                    fldTag = fldTag,
                    fldTitle = fldTitle,
                    fldDescription = fldDescription,

                    // ✅ SAVE PICKED DATE
                    fldDate = fldDate,

                    Details = new List<WhatsNewDetailModel>()
                };


                // Add detail bullets
                if (DetailBullets != null)
                {
                    foreach (var detail in DetailBullets)
                    {
                        if (!string.IsNullOrWhiteSpace(detail))
                        {
                            update.Details.Add(new WhatsNewDetailModel
                            {
                                fldDetail = detail
                            });
                        }
                    }
                }


                _db.WhatsNew.Add(update);

                await _db.SaveChangesAsync();

                TempData["Success"] = "Update published successfully.";

                return RedirectToAction("Admin");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction("Admin");
            }
        }


        // ================================
        // DELETE UPDATE
        // ================================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var update = await _db.WhatsNew
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x => x.fldId == id);

                if (update == null)
                {
                    return Json(new { success = false, message = "Not found." });
                }

                _db.WhatsNew.Remove(update);

                await _db.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        // ================================
        // GET SINGLE UPDATE (Optional future Edit feature)
        // ================================
        public async Task<IActionResult> Get(int id)
        {
            var update = await _db.WhatsNew
                .Include(x => x.Details)
                .FirstOrDefaultAsync(x => x.fldId == id);

            if (update == null)
                return NotFound();

            return Json(update);
        }


        // ================================
        // EDIT UPDATE (Optional future feature)
        // ================================
        [HttpPost]
        public async Task<IActionResult> Edit(
            int fldId,
            string fldVersion,
            string fldTag,
            string fldTitle,
            string fldDescription)
        {
            var update = await _db.WhatsNew
                .FirstOrDefaultAsync(x => x.fldId == fldId);

            if (update == null)
                return Json(new { success = false });

            update.fldVersion = fldVersion;
            update.fldTag = fldTag;
            update.fldTitle = fldTitle;
            update.fldDescription = fldDescription;

            await _db.SaveChangesAsync();

            return Json(new { success = true });
        }

    }
}