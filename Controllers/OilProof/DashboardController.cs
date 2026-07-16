using Microsoft.AspNetCore.Mvc;
using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.OilProof;
using System.Diagnostics;
using System;

namespace IoT_Engineering_Dashboard.Controllers
{
    public class DashboardController : Controller
    {
        private readonly DbContextParameters _db;
        public static Process? PythonProcess; // For Python Script
        

        public DashboardController(DbContextParameters db)
        {
            _db = db;
            
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult MC33_Dashboard()
        {
            return View("~/Views/OilProof/MC33_Dashboard.cshtml"); // Custom Views Location
        }

        [HttpPost]

        public IActionResult DashboardDetails(string chartId, string chartName, string chartData, string ucl, string lcl)
        {
            ViewBag.ChartId = chartId;
            ViewBag.ChartName = chartName;
            ViewBag.ChartData = chartData;
            ViewBag.ChartUCL = ucl;
            ViewBag.ChartLCL = lcl;
            return View("~/Views/OilProof/DashboardDetails.cshtml"); // Custom Views Location
        }

        [HttpPost]
        public List<object> GetParameterData()
        {
            // Fetch the latest 60 records once
            var latestRecords = _db.RPI_OilProofMonitoring
                .Where(x  => x.fldMachineId == "P1-O-EIM33")
                .OrderByDescending(x => x.fldId)
                .Take(60)
                .ToList()
                .OrderBy(x => x.fldId) // reorder ascending
                .ToList();

            // Initialize list to hold all data
            List<object> data = new List<object>();

            // Helper function to select a list of values
            List<T> SelectField<T>(Func<MachineMonitoring, T> selector)
            {
                return latestRecords.Select(selector).ToList();
            }


            #region <-- List Monitoring -->
            data.Add(SelectField(x => x.fldTankTempA)); // Index 1
            data.Add(SelectField(x => x.fldTankTempB)); // Index 2
            data.Add(SelectField(x => x.fldMotionValA));
            data.Add(SelectField(x => x.fldMotionValB));
            data.Add(SelectField(x => x.fldPumpRevolutionA));
            data.Add(SelectField(x => x.fldPumpRevolutionB));
            data.Add(SelectField(x => x.fldReturnValA));
            data.Add(SelectField(x => x.fldReturnValB));
            data.Add(SelectField(x => x.fldPumpPresA));
            data.Add(SelectField(x => x.fldPumpPresB));
            data.Add(SelectField(x => x.fldMixRise));
            #endregion

            #region <-- List Details of Temp. -->
            data.Add(SelectField(x => x.fldTankLiquidA));
            data.Add(SelectField(x => x.fldTankLiquidB));
            data.Add(SelectField(x => x.fldTankRoomA));
            data.Add(SelectField(x => x.fldTankRoomB));
            data.Add(SelectField(x => x.fldHoseTempA));
            data.Add(SelectField(x => x.fldHoseTempB));
            data.Add(SelectField(x => x.fldMixingHead));
            #endregion

            return data;
        }

        [HttpPost]
        public List<object> GetLatestData()
        {
            // Fetch the latest 60 records once
            var latestRecords = _db.RPI_OilProofMonitoring
                .Where(x => x.fldMachineId == "P1-O-EIM33")
                .OrderByDescending(x => x.fldId)
                .Take(1)
                .ToList();


            // Initialize list to hold all data
            List<object> latestData = new List<object>();

            // Helper function to select a list of values
            List<T> SelectField<T>(Func<MachineMonitoring, T> selector)
            {
                return latestRecords.Select(selector).ToList();
            }


            #region <-- List Monitoring -->
            latestData.Add(SelectField(x => x.fldTankTempA));
            latestData.Add(SelectField(x => x.fldTankTempB)); 
            latestData.Add(SelectField(x => x.fldMotionValA));
            latestData.Add(SelectField(x => x.fldMotionValB));
            latestData.Add(SelectField(x => x.fldPumpRevolutionA));
            latestData.Add(SelectField(x => x.fldPumpRevolutionB));
            latestData.Add(SelectField(x => x.fldReturnValA));
            latestData.Add(SelectField(x => x.fldReturnValB));
            latestData.Add(SelectField(x => x.fldPumpPresA));
            latestData.Add(SelectField(x => x.fldPumpPresB));
            latestData.Add(SelectField(x => x.fldMixRise));
            #endregion

            #region <-- List Details of Temp. -->
            latestData.Add(SelectField(x => x.fldTankLiquidA));
            latestData.Add(SelectField(x => x.fldTankLiquidB));
            latestData.Add(SelectField(x => x.fldHoseTempA));
            latestData.Add(SelectField(x => x.fldHoseTempB));
            latestData.Add(SelectField(x => x.fldTankRoomA));
            latestData.Add(SelectField(x => x.fldTankRoomB));
            latestData.Add(SelectField(x => x.fldMixingHead));
            #endregion

        

            return latestData;
        }

        [HttpPost]
        public List<object> GetControlLimit()
        {
            // Fetch the latest 60 records once
            var cntrlLimit = _db.RPI_ControlLimit
                .Where(x => x.fldMachineId == "P1-O-EIM33")
                .OrderByDescending(x => x.fldId)
                .Take(1)
                .ToList();


            // Initialize list to hold all data
            List<object> limitData = new List<object>();

            // Helper function to select a list of values
            List<T> SelectField<T>(Func<ControlLimit, T> selector)
            {
                return cntrlLimit.Select(selector).ToList();
            }


            #region <-- List Monitoring -->
            limitData.Add(SelectField(x => x.fldTankTemp_upA));
            limitData.Add(SelectField(x => x.fldTankTemp_lowA));
            limitData.Add(SelectField(x => x.fldTankTemp_upB));
            limitData.Add(SelectField(x => x.fldTankTemp_lowB));
            limitData.Add(SelectField(x => x.fldPumpRevolution_upA));
            limitData.Add(SelectField(x => x.fldPumpRevolution_lowA));
            limitData.Add(SelectField(x => x.fldPumpRevolution_upB));
            limitData.Add(SelectField(x => x.fldPumpRevolution_lowB));
            limitData.Add(SelectField(x => x.fldPumpPres_upA));
            limitData.Add(SelectField(x => x.fldPumpPres_lowA));
            limitData.Add(SelectField(x => x.fldPumpPres_upB));
            limitData.Add(SelectField(x => x.fldPumpPres_lowB));
            limitData.Add(SelectField(x => x.fldMotionVal_upA));
            limitData.Add(SelectField(x => x.fldMotionVal_lowA));
            limitData.Add(SelectField(x => x.fldMotionVal_upB));
            limitData.Add(SelectField(x => x.fldMotionVal_lowB));
            limitData.Add(SelectField(x => x.fldReturnVal_upA));
            limitData.Add(SelectField(x => x.fldReturnVal_lowA));
            limitData.Add(SelectField(x => x.fldReturnVal_upB));
            limitData.Add(SelectField(x => x.fldReturnVal_lowB));
            limitData.Add(SelectField(x => x.fldMixRise_up));
            limitData.Add(SelectField(x => x.fldMixRise_low));
            #endregion

            #region <-- List Details of Temp. -->
            limitData.Add(SelectField(x => x.fldTankLiquid_upA));
            limitData.Add(SelectField(x => x.fldTankLiquid_lowA));
            limitData.Add(SelectField(x => x.fldTankLiquid_upB));
            limitData.Add(SelectField(x => x.fldTankLiquid_lowB));
            limitData.Add(SelectField(x => x.fldTankRoom_upA));
            limitData.Add(SelectField(x => x.fldTankRoom_lowA));
            limitData.Add(SelectField(x => x.fldTankRoom_upB));
            limitData.Add(SelectField(x => x.fldTankRoom_lowB));
            limitData.Add(SelectField(x => x.fldHoseTemp_upA));
            limitData.Add(SelectField(x => x.fldHoseTemp_lowA));
            limitData.Add(SelectField(x => x.fldHoseTemp_upB));
            limitData.Add(SelectField(x => x.fldHoseTemp_lowB));
            limitData.Add(SelectField(x => x.fldMixingHead_up));
            limitData.Add(SelectField(x => x.fldMixingHead_low));
            #endregion


            return limitData;
        }




    }
}
