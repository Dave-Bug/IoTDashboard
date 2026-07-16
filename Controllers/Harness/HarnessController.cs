using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.Harness;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IoT_Engineering_Dashboard.Controllers.Harness
{
    public class HarnessController : Controller
    {
        private readonly HarnessDbContextParameters _harnessDb;
        private readonly EMSDbContextParameters _emsDb;

        public HarnessController(
            HarnessDbContextParameters harnessDb,
            EMSDbContextParameters emsDb)
        {
            _harnessDb = harnessDb;
            _emsDb = emsDb;
        }

        // ================================
        // SHARED DATA LOADER (NO DUPLICATE CODE)
        // ================================
        private async Task<(List<HarnessMachine> machines,
                            int totalMachines,
                            int activeMachines,
                            int totalQuantity,
                            int totalCount)> LoadDashboardData()
        {
            // 1. Get EMS machines
            var emsMachines = await _emsDb.MachineList
                .AsNoTracking()
                .Where(x => x.fldMachineID.Contains("P1-H-ALATCM"))
                .ToListAsync();

            // 2. Get Harness machines
            var harnessMachines = await _harnessDb.Machines
                .AsNoTracking()
                .ToListAsync();

            // 3. FAST lookup (important for polling every 2 sec)
            var harnessLookup = harnessMachines
                .Where(m => !string.IsNullOrEmpty(m.fldMachineID))
                .GroupBy(m => m.fldMachineID!)
                .ToDictionary(g => g.Key, g => g.Last());

            // 4. Merge
            var mergedMachines = emsMachines.Select(e =>
            {
                harnessLookup.TryGetValue(e.fldMachineID, out var h);

                return new HarnessMachine
                {
                    fldMachineID = e.fldMachineID,
                    fldModel = $"{e.fldManufacturer} - {e.fldModel}",
                    fldApplicator = h?.fldApplicator ?? "N/A",
                    fldShopOrder = h?.fldShopOrder ?? "N/A",
                    fldStatus = e.fldStatus,
                    fldActive = e.fldActive == 1,
                    fldQuantity = h?.fldQuantity ?? 0,
                    fldCount = h?.fldCount ?? 0
                };
            }).ToList();

            return (
                mergedMachines,
                mergedMachines.Count,
                mergedMachines.Count(m => m.fldActive),
                mergedMachines.Sum(m => m.fldQuantity),
                mergedMachines.Sum(m => m.fldCount)
            );
        }

        // ================================
        // INITIAL PAGE LOAD
        // ================================
        public async Task<IActionResult> Index()
        {
            var data = await LoadDashboardData();

            ViewBag.TotalMachines = data.totalMachines;
            ViewBag.ActiveMachines = data.activeMachines;
            ViewBag.TotalQuantity = data.totalQuantity;
            ViewBag.TotalCount = data.totalCount;

            var model = new HarnessModel
            {
                Machines = data.machines,
                MachineLists = new List<HarnessMachine>()
            };

            return View(model);
        }

        // ================================
        // AJAX REFRESH (EVERY 2 SECONDS)
        // ================================
        [HttpGet]
        public async Task<IActionResult> GetMachineData()
        {
            var data = await LoadDashboardData();

            return Json(new
            {
                totalMachines = data.totalMachines,
                activeMachines = data.activeMachines,
                totalQuantity = data.totalQuantity,
                totalCount = data.totalCount,
                machines = data.machines.Select(m => new
                {
                    machineID = m.fldMachineID,
                    model = m.fldModel,
                    status = m.fldStatus,
                    applicator = m.fldApplicator,
                    shopOrder = m.fldShopOrder,
                    quantity = m.fldQuantity,
                    count = m.fldCount
                })
            });
        }
    }
}