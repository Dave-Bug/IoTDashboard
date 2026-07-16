using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models;
using IoT_Engineering_Dashboard.Models.OilProof;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Reflection.PortableExecutable;

namespace IoT_Engineering_Dashboard.Controllers.OilProof
{
    public class OilProofMachinesController : Controller
    {
        private readonly EMSDbContextParameters _db;
        public OilProofMachinesController(EMSDbContextParameters db)
        {
            _db = db;
        }

        public IActionResult EpoxyInjectionMachines(string FilterStatus)
        {
            // BASE QUERY
            var machineQuery = _db.EMS_MachineMasterlist
                .Where(x => x.fldMachineID.StartsWith("P1-O-EIM"));

            // FILTER
            if (!string.IsNullOrEmpty(FilterStatus))
            {
                machineQuery = machineQuery.Where(x => x.fldStatus == FilterStatus);
            }

            // SORT
            machineQuery = machineQuery.OrderBy(x => x.fldID);

            // PROJECT TO DTO
            var machineList = machineQuery
                .Select(x => new OPMachineList
                {
                    fldID = (int)x.fldID,
                    fldMachineID = x.fldMachineID,
                    fldMachineNo = x.fldMachineNo,
                    fldStatus = x.fldStatus
                })
                .ToList();

            // MACHINE STATUS SUMMARY
            var machineCounter = _db.EMS_MachineMasterlist
                .Where(x => x.fldMachineID.StartsWith("P1-O-EIM"))
                .GroupBy(x => 1)
                .Select(g => new OPMachineCounter
                {
                    MachineTotal = g.Count(),
                    MachineOperational = g.Count(x => x.fldStatus == "Operational"),
                    MachineForRepair = g.Count(x => x.fldStatus == "For Repair"),
                    MachineMonitoring = g.Count(x => x.fldStatus == "Monitoring"),
                    MachineDown = g.Count(x => x.fldStatus == "Down")
                })
                .FirstOrDefault() ?? new OPMachineCounter();

            // VIEW MODEL
            var viewModel = new OilProofModel
            {
                MachineCounter = machineCounter,
                MachineList = machineList,
                FilterStatus = FilterStatus
            };

            return View("~/Views/OilProof/EpoxyInjectionMachines.cshtml", viewModel);
        }


        public IActionResult Index()
        {
            return View();
        }
    }
}
