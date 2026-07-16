using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.Molding;
using Microsoft.AspNetCore.Mvc;

namespace IoT_Engineering_Dashboard.Controllers.Molding
{
    public class MoldingController : Controller
    {
        private readonly MoldingDbContextParameters _db;

        public MoldingController(MoldingDbContextParameters db)
        {
            _db = db;
        }

        // ─────────────────────────────────────────
        //  DASHBOARD
        // ─────────────────────────────────────────
        public IActionResult Dashboard(string search)
        {
            var allMachineIds = _db.IoT_Nissei
                .Select(m => m.fldMachineID)
                .ToList();

            var machineList = allMachineIds
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(m => m)
                .ToList();

            if (!string.IsNullOrEmpty(search))
            {
                machineList = machineList
                    .Where(m => m.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(machineList);
        }

        // ─────────────────────────────────────────
        //  MACHINE DETAILS
        // ─────────────────────────────────────────
        public IActionResult MachineDetails(string machineId)
        {
            if (string.IsNullOrEmpty(machineId))
                return RedirectToAction("Dashboard");

            ViewBag.MachineId = machineId;

            var latest = _db.IoT_Nissei
                .Where(x => x.fldMachineID != null && x.fldMachineID.Trim() == machineId.Trim())
                .OrderByDescending(x => x.fldId)
                .FirstOrDefault();

            return View(latest);
        }

        // ─────────────────────────────────────────
        //  CHECK LATEST ID (lightweight poll)
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult GetLatestId(string machineId)
        {
            var trimmedId = machineId.Trim();

            var latestId = _db.IoT_Nissei
                .Where(x => x.fldMachineID != null && x.fldMachineID.Trim() == trimmedId)
                .OrderByDescending(x => x.fldId)
                .Select(x => x.fldId)
                .FirstOrDefault();

            return Json(new { latestId });
        }

        // ─────────────────────────────────────────
        //  GET LATEST RECORD META (header bar)
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult GetLatestRecordMeta(string machineId)
        {
            var trimmedId = machineId.Trim();

            var latest = _db.IoT_Nissei
                .Where(x => x.fldMachineID != null && x.fldMachineID.Trim() == trimmedId)
                .OrderByDescending(x => x.fldId)
                .FirstOrDefault();

            if (latest == null)
                return Json(new { date = "--", time = "--", lot = "--", moldCode = "--", moldDataName = "--" });

            return Json(new
            {
                date         = latest.fldDate,
                time         = latest.fldTime,
                lot          = latest.fldLot,
                moldCode     = latest.fldMoldCode,
                moldDataName = latest.fldMoldDataName
            });
        }
        [HttpGet]
        public IActionResult GetTempStandards(string machineId)
        {
            var trimmedId = machineId?.Trim();
            
            var standards = _db.TempZones
                .FirstOrDefault(x => x.fldMachineID == trimmedId);
            
            if (standards == null)
                return Json(new { });
            
            return Json(new
            {
                feed = standards.fldFeed,
                front = standards.fldFront,
                nozzle = standards.fldNozzle,
                middle = standards.fldMiddle,
                rear1 = standards.fldRear1,
                rear2 = standards.fldRear2
            });
        }

        // ─────────────────────────────────────────
        //  GET MACHINE SUMMARY (dashboard cards)
        // ─────────────────────────────────────────

        [HttpPost]
        public IActionResult GetMachineSummary(string machineId)
        {
            var trimmedId = machineId.Trim();

            // ✅ STEP 1: Get latest reset (shot = 1)
            var lastResetId = _db.IoT_Nissei
                .Where(x =>
                    x.fldMachineID != null &&
                    x.fldMachineID.Trim() == trimmedId &&
                    x.fldShots == "1"
                )
                .OrderByDescending(x => x.fldId)
                .Select(x => x.fldId)
                .FirstOrDefault();

            // ❗ If no reset found, fallback to latest 300 rows
            var query = _db.IoT_Nissei
                .Where(x =>
                    x.fldMachineID != null &&
                    x.fldMachineID.Trim() == trimmedId
                );

            if (lastResetId > 0)
            {
                query = query.Where(x => x.fldId >= lastResetId);
            }
            else
            {
                query = query
                    .OrderByDescending(x => x.fldId)
                    .Take(300)
                    .OrderBy(x => x.fldId);
            }

            // ✅ STEP 2: Fetch ONLY needed columns
            var run = query
                .Select(x => new
                {
                    x.fldId,
                    x.fldShots,
                    x.fldFillTime,
                    x.fldNozzle,
                    x.fldMiddle,
                    x.fldRear1,
                    x.fldRear2,
                    x.fldFeed,
                    x.fldFront,
                    x.fldMoldDataName
                })
                .OrderBy(x => x.fldId)
                .ToList();

            if (!run.Any())
            {
                return Json(new {
                    shots="--", nozzle="--", middle="--",
                    feed="--", rear1="--", front="--", mold="--", rear2="--",
                    fillMean="--", ngPercent="--", okPercent="--", fillmin="--", fillmax="--"
                });
            }

            var latest = run.Last();

            // ✅ STEP 3: Convert fill times
            var fillTimes = run
                .Select(x => decimal.TryParse(x.fldFillTime, out var v) ? (decimal?)v : null)
                .Where(v => v.HasValue)
                .Select(v => v.Value)
                .ToList();



            if (!fillTimes.Any())
            {
                return Json(new
                {
                    shots = latest.fldShots,
                    nozzle = latest.fldNozzle,
                    middle = latest.fldMiddle,
                    rear1 = latest.fldRear1,
                    rear2 = latest.fldRear2,
                    feed = latest.fldFeed,
                    front = latest.fldFront,
                    mold = latest.fldMoldDataName,

                    fillMean = "--",
                    minFill = "--",   // ✅ NEW
                    maxFill = "--",   // ✅ NEW
                    ngPercent = "--",
                    okPercent = "--"
                });
            }
                 var minFill = fillTimes.Min();
            var maxFill = fillTimes.Max();

            // ✅ STEP 4: BASELINE = first 20 shots
            var baseline = run
                .Take(20)
                .Select(x => decimal.TryParse(x.fldFillTime, out var v) ? (decimal?)v : null)
                .Where(v => v.HasValue)
                .Select(v => Math.Round(v.Value, 2))
                .ToList();

            if (!baseline.Any())
            {
                return Json(new
                {
                    shots = latest.fldShots,
                    nozzle = latest.fldNozzle,
                    middle = latest.fldMiddle,
                    rear1 = latest.fldRear1,
                    rear2 = latest.fldRear2,
                    feed = latest.fldFeed,
                    front = latest.fldFront,
                    mold = latest.fldMoldDataName,
                    fillMean = "--",
                    fillmin = "--",
                    fillmax = "--",
                    ngPercent = "--",
                    okPercent = "--"
                });
            }

            // ✅ MODE (baseline)
            var baselineMode = baseline
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            // ✅ STEP 5: TOLERANCE ±10%
            var lower = baselineMode * 0.9m;
            var upper = baselineMode * 1.1m;

            int ok = fillTimes.Count(x => x >= lower && x <= upper);
            int ng = fillTimes.Count(x => x < lower || x > upper);
            int total = fillTimes.Count;

            decimal okPercent = total > 0 ? (ok * 100m / total) : 0;
            decimal ngPercent = total > 0 ? (ng * 100m / total) : 0;

            // ✅ FINAL RESPONSE
            return Json(new
            {
                shots = latest.fldShots,
                nozzle = latest.fldNozzle,
                middle = latest.fldMiddle,
                rear1 = latest.fldRear1,
                rear2 = latest.fldRear2,
                feed = latest.fldFeed,
                front = latest.fldFront,
                mold = latest.fldMoldDataName,

                fillMean = baselineMode.ToString("0.00"),
                fillmin = minFill.ToString("0.00"),
                fillmax = maxFill.ToString("0.00"),
                ngPercent = ngPercent.ToString("0.0") + "%",
                okPercent = okPercent.ToString("0.0") + "%"
            });
        }

        // ─────────────────────────────────────────
        //  GET ALL MACHINES LATEST ID (dashboard poll)
        // ─────────────────────────────────────────
        [HttpPost]
        public IActionResult GetAllMachinesLatestId()
        {
            var allMachineIds = _db.IoT_Nissei
                .Select(m => m.fldMachineID)
                .ToList()
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .Select(m => m!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var result = allMachineIds.Select(id =>
            {
                var latestId = _db.IoT_Nissei
                    .Where(x => x.fldMachineID != null && x.fldMachineID.Trim() == id)
                    .OrderByDescending(x => x.fldId)
                    .Select(x => x.fldId)
                    .FirstOrDefault();

                return new { machineId = id, latestId };
            }).ToList();

            return Json(result);
        }

        // ─────────────────────────────────────────
        //  GET MOLDING PARAMETER DATA (chart data)
        // ─────────────────────────────────────────
        [HttpPost]
        public List<object> GetMoldingParameterData(string machineId)
        {
            var trimmedId = machineId?.Trim();

            var latestRecords = _db.IoT_Nissei
                .Where(x => x.fldMachineID != null && x.fldMachineID.Trim() == trimmedId)
                .OrderByDescending(x => x.fldId)
                .Take(60)
                .ToList()
                .OrderBy(x => x.fldId)
                .ToList();

            List<object> data = new List<object>();
            List<T> SelectField<T>(Func<NissieMolding, T> selector) =>
                latestRecords.Select(selector).ToList();

            #region Molding Parameters
            data.Add(SelectField(x => x.fldShots));
            data.Add(SelectField(x => x.fldFillTime));
            data.Add(SelectField(x => x.fldInjLapTMPos));
            data.Add(SelectField(x => x.fldInjectReady));
            data.Add(SelectField(x => x.fldVPChgover));
            data.Add(SelectField(x => x.fldSRWMostFWD));
            data.Add(SelectField(x => x.fldInjEndPos));
            data.Add(SelectField(x => x.fldVPChgP));
            data.Add(SelectField(x => x.fldSRWMostFWDP));
            data.Add(SelectField(x => x.fldInjPeakP));
            data.Add(SelectField(x => x.fldInjLapPPos));
            data.Add(SelectField(x => x.fldSectionAvgP));
            data.Add(SelectField(x => x.fldInjStartP));
            data.Add(SelectField(x => x.fldInjStroke));
            data.Add(SelectField(x => x.fldInjPLapPos));
            data.Add(SelectField(x => x.fldPLastTm));
            data.Add(SelectField(x => x.fldMtgReady));
            data.Add(SelectField(x => x.fldSrwRotCount));
            data.Add(SelectField(x => x.fldMtgTrq));
            data.Add(SelectField(x => x.fldMtgDecVSt));
            data.Add(SelectField(x => x.fldMtgStop));
            data.Add(SelectField(x => x.fldPrePackDstnc));
            data.Add(SelectField(x => x.fldPrePackAngle));
            data.Add(SelectField(x => x.fldCycleTM));
            data.Add(SelectField(x => x.fldNozzle));
            data.Add(SelectField(x => x.fldFront));
            data.Add(SelectField(x => x.fldMiddle));
            data.Add(SelectField(x => x.fldRear1));
            data.Add(SelectField(x => x.fldRear2));
            data.Add(SelectField(x => x.fldFeed));
            #endregion

            return data;
        }

        // ─────────────────────────────────────────
        //  GET LATEST MOLDING DATA (current values)
        // ─────────────────────────────────────────
        [HttpPost]
        public List<object> GetLatestMoldingData(string machineId)
        {
            var trimmedId = machineId?.Trim();

            var latest = _db.IoT_Nissei
                .Where(x => x.fldMachineID != null && x.fldMachineID.Trim() == trimmedId)
                .OrderByDescending(x => x.fldId)
                .Take(1)
                .ToList();

            List<object> latestData = new List<object>();
            List<T> SelectField<T>(Func<NissieMolding, T> selector) =>
                latest.Select(selector).ToList();

            #region Molding Parameters
            latestData.Add(SelectField(x => x.fldShots));
            latestData.Add(SelectField(x => x.fldFillTime));
            latestData.Add(SelectField(x => x.fldInjLapTMPos));
            latestData.Add(SelectField(x => x.fldInjectReady));
            latestData.Add(SelectField(x => x.fldVPChgover));
            latestData.Add(SelectField(x => x.fldSRWMostFWD));
            latestData.Add(SelectField(x => x.fldInjEndPos));
            latestData.Add(SelectField(x => x.fldVPChgP));
            latestData.Add(SelectField(x => x.fldSRWMostFWDP));
            latestData.Add(SelectField(x => x.fldInjPeakP));
            latestData.Add(SelectField(x => x.fldInjLapPPos));
            latestData.Add(SelectField(x => x.fldSectionAvgP));
            latestData.Add(SelectField(x => x.fldInjStartP));
            latestData.Add(SelectField(x => x.fldInjStroke));
            latestData.Add(SelectField(x => x.fldInjPLapPos));
            latestData.Add(SelectField(x => x.fldPLastTm));
            latestData.Add(SelectField(x => x.fldMtgReady));
            latestData.Add(SelectField(x => x.fldSrwRotCount));
            latestData.Add(SelectField(x => x.fldMtgTrq));
            latestData.Add(SelectField(x => x.fldMtgDecVSt));
            latestData.Add(SelectField(x => x.fldMtgStop));
            latestData.Add(SelectField(x => x.fldPrePackDstnc));
            latestData.Add(SelectField(x => x.fldPrePackAngle));
            latestData.Add(SelectField(x => x.fldCycleTM));
            latestData.Add(SelectField(x => x.fldNozzle));
            latestData.Add(SelectField(x => x.fldFront));
            latestData.Add(SelectField(x => x.fldMiddle));
            latestData.Add(SelectField(x => x.fldRear1));
            latestData.Add(SelectField(x => x.fldRear2));
            latestData.Add(SelectField(x => x.fldFeed));
            #endregion

            return latestData;
        }

        // ─────────────────────────────────────────
        //  GET CONTROL LIMITS (UCL / AVG / LCL)
        // ─────────────────────────────────────────
        [HttpPost]
        public List<object> GetMoldingControlLimit(string machineId)
        {
            var trimmedId = machineId?.Trim();

            var records = _db.IoT_Nissei
                .Where(x => x.fldMachineID != null && x.fldMachineID.Trim() == trimmedId)
                .OrderByDescending(x => x.fldId)
                .Take(60)
                .ToList();

            List<object> limitData = new List<object>();

            List<decimal?> CalcLimit(Func<NissieMolding, string> selector)
            {
                var values = records
                    .Select(selector)
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Select(v => decimal.TryParse(v, out var num) ? (decimal?)num : null)
                    .Where(v => v.HasValue)
                    .ToList();

                if (!values.Any())
                    return new List<decimal?> { null, null, null };

                return new List<decimal?>
                {
                    values.Min(),      // LCL
                    values.Max(),      // UCL
                    values.Average()   // AVG
                };
            }

            #region Control Limits
            limitData.Add(CalcLimit(x => x.fldShots));
            limitData.Add(CalcLimit(x => x.fldFillTime));
            limitData.Add(CalcLimit(x => x.fldInjLapTMPos));
            limitData.Add(CalcLimit(x => x.fldInjectReady));
            limitData.Add(CalcLimit(x => x.fldVPChgover));
            limitData.Add(CalcLimit(x => x.fldSRWMostFWD));
            limitData.Add(CalcLimit(x => x.fldInjEndPos));
            limitData.Add(CalcLimit(x => x.fldVPChgP));
            limitData.Add(CalcLimit(x => x.fldSRWMostFWDP));
            limitData.Add(CalcLimit(x => x.fldInjPeakP));
            limitData.Add(CalcLimit(x => x.fldInjLapPPos));
            limitData.Add(CalcLimit(x => x.fldSectionAvgP));
            limitData.Add(CalcLimit(x => x.fldInjStartP));
            limitData.Add(CalcLimit(x => x.fldInjStroke));
            limitData.Add(CalcLimit(x => x.fldInjPLapPos));
            limitData.Add(CalcLimit(x => x.fldPLastTm));
            limitData.Add(CalcLimit(x => x.fldMtgReady));
            limitData.Add(CalcLimit(x => x.fldSrwRotCount));
            limitData.Add(CalcLimit(x => x.fldMtgTrq));
            limitData.Add(CalcLimit(x => x.fldMtgDecVSt));
            limitData.Add(CalcLimit(x => x.fldMtgStop));
            limitData.Add(CalcLimit(x => x.fldPrePackDstnc));
            limitData.Add(CalcLimit(x => x.fldPrePackAngle));
            limitData.Add(CalcLimit(x => x.fldCycleTM));
            limitData.Add(CalcLimit(x => x.fldNozzle));
            limitData.Add(CalcLimit(x => x.fldFront));
            limitData.Add(CalcLimit(x => x.fldMiddle));
            limitData.Add(CalcLimit(x => x.fldRear1));
            limitData.Add(CalcLimit(x => x.fldRear2));
            limitData.Add(CalcLimit(x => x.fldFeed));
            #endregion

            return limitData;
        }
    }
}