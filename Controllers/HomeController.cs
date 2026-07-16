// In HomeController.cs
using IoT_Engineering_Dashboard.Data;                    // for WhatsNewDbContextParameters
using IoT_Engineering_Dashboard.Models.WhatsNew;         // for WhatsNewModel
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class HomeController : Controller
{
    private readonly WhatsNewDbContextParameters _whatsNewDb;  // rename if needed to avoid confusion

    public HomeController(WhatsNewDbContextParameters whatsNewDb /* other dependencies */)
    {
        _whatsNewDb = whatsNewDb;
        // ...
    }

    public async Task<IActionResult> Index()
    {
        // Fetch recent updates (you can limit or filter as needed)
        var recentUpdates = await _whatsNewDb.WhatsNew
            .Include(x => x.Details)
            .OrderByDescending(x => x.fldDate)
            .Take(5)                   // ← optional: show only latest 5 in modal
            .ToListAsync();

        // Pass to view (even empty list is fine – no null)
        return View(recentUpdates);
    }
}