using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.PowerMonitoring;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using System.Text;
using IoT_Engineering_Dashboard.Models.PowerMonitoring.VoltageSummary;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ClosedXML.Excel;

namespace IoT_Engineering_Dashboard.Controllers.PowerMonitoring
{

    public class PowerMonitoringController : Controller
    {
        private readonly PowerMonitoringDbContextParameters _db;

        public PowerMonitoringController(PowerMonitoringDbContextParameters db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> LoadTab(string name)
        {
            var validTabs = new[] { "charts", "pqanalysis", "voltagesummary" };

            if (string.IsNullOrEmpty(name) || !validTabs.Contains(name.ToLower()))
                return NotFound();

            object model = null;

            switch (name.ToLower())
            {
                
                case "voltagesummary":
                    var vm = new VoltageSummaryData
                    {
                        WeeklyStats = await GetVoltageSummaryDataAsync("PQ_ANALYSIS"),
                        EventLog = await _db.AlertData
                                            .Where(a => a.fldSubject.Contains("Building"))
                                            .Take(200)           // ← Unang kukuha ng 200 records (random)
                                            .OrderByDescending(a => a.fldTimestamp)  // ← Then saka i-sort
                                            .ToListAsync()
                    };
                    return PartialView("~/Views/PowerMonitoring/Tabs/voltagesummary.cshtml", vm);
                    break;

                default:
                    model = null; // Or fetch default data if any
                    break;
            }

            return PartialView($"~/Views/PowerMonitoring/Tabs/{name}.cshtml", model);
        }

        [HttpGet]
        public IActionResult GetCurrentMonthDailySystemConsumption()
        {
            var today = DateTime.Today;
            DateTime startDate, endDate;

            // Compute cutoff range: 26th → 25th
            if (today.Day >= 26)
            {
                startDate = new DateTime(today.Year, today.Month, 26);
                endDate = new DateTime(today.Year, today.Month, 25).AddMonths(1);
            }
            else
            {
                startDate = new DateTime(today.Year, today.Month, 26).AddMonths(-1);
                endDate = new DateTime(today.Year, today.Month, 25);
            }

            // Fetch data for each building separately
            var building4Prod = GetBuildingCumulativeWithReset("PQ_ANALYSIS", startDate, endDate);
            var building4Util = GetBuildingCumulativeWithReset("PQ_ANALYSIS_U", startDate, endDate);
            var building1 = GetBuildingCumulativeWithReset("PQ_ANALYSIS_B1", startDate, endDate);
            var building2 = GetBuildingCumulativeWithReset("PQ_ANALYSIS_B2", startDate, endDate);
            var building3 = GetBuildingCumulativeWithReset("PQ_ANALYSIS_B3", startDate, endDate);
            var building3e = GetBuildingCumulativeWithReset("PQ_ANALYSIS_B3E", startDate, endDate);
            var building4tc = GetBuildingCumulativeWithReset("PQ_ANALYSIS_TC", startDate, endDate);

            // Generate date labels
            var labels = new List<string>();
            for (int i = 0; i <= (endDate - startDate).Days; i++)
            {
                labels.Add(startDate.AddDays(i).ToString("MM-dd"));
            }

            return Json(new
            {
                labels = labels,
                PQ_ANALYSIS = building4Prod,
                PQ_ANALYSIS_U = building4Util,
                PQ_ANALYSIS_B1 = building1,
                PQ_ANALYSIS_B2 = building2,
                PQ_ANALYSIS_B3 = building3,
                PQ_ANALYSIS_B3E = building3e,
                PQ_ANALYSIS_TC = building4tc
            }, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });
        }
        private List<double> GetBuildingCumulativeWithReset(string tableName, DateTime startDate, DateTime endDate)
        {
            // Whitelist validation
            var allowedTables = new[] { "PQ_ANALYSIS", "PQ_ANALYSIS_U", "PQ_ANALYSIS_B1", "PQ_ANALYSIS_B2", "PQ_ANALYSIS_B3", "PQ_ANALYSIS_B3E", "PQ_ANALYSIS_TC"  };
            if (!allowedTables.Contains(tableName))
                throw new ArgumentException("Invalid table name");

            string connString = _db.Database.GetDbConnection().ConnectionString;
            var rawReadings = new Dictionary<DateTime, double>();

            var (energyColumn, dateColumn) = GetColumnMappings(tableName);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Get last reading BEFORE start date (needed for first delta calculation)
                string prevDayQuery = $@"
            SELECT TOP 1 {energyColumn} AS EnergyValue
            FROM [dbo].[{tableName}]
            WHERE {dateColumn} < @StartDate
            ORDER BY {dateColumn} DESC";

                double dayBeforeStart = 0;
                using (SqlCommand prevCmd = new SqlCommand(prevDayQuery, conn))
                {
                    prevCmd.Parameters.AddWithValue("@StartDate", startDate);
                    var result = prevCmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        dayBeforeStart = Convert.ToDouble(result);
                    }
                }

                // Get readings within the date range
                string query = $@"
            WITH RankedData AS (
                SELECT CAST({dateColumn} AS DATE) AS RecordDate,
                       {energyColumn} AS EnergyValue,
                       ROW_NUMBER() OVER (
                           PARTITION BY CAST({dateColumn} AS DATE)
                           ORDER BY {dateColumn} DESC
                       ) AS rn
                FROM [dbo].[{tableName}]
                WHERE {dateColumn} >= @StartDate AND {dateColumn} <= @EndDate
            )
            SELECT RecordDate, EnergyValue
            FROM RankedData
            WHERE rn = 1
            ORDER BY RecordDate ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var date = Convert.ToDateTime(reader["RecordDate"]).Date;
                            var value = reader["EnergyValue"] != DBNull.Value
                                ? Convert.ToDouble(reader["EnergyValue"])
                                : 0;
                            rawReadings[date] = value;
                        }
                    }
                }

                // Calculate cumulative with reset on 26th
                var cumulativeValues = new List<double>();
                double monthlyTotal = 0;
                double lastMeterReading = dayBeforeStart;
                bool hasFirstReading = false;

                for (int i = 0; i <= (endDate - startDate).Days; i++)
                {
                    var currentDate = startDate.AddDays(i);

                    if (rawReadings.TryGetValue(currentDate, out double currentReading))
                    {
                        if (!hasFirstReading)
                        {
                            // First day of period (26th) - reset to 0
                            //monthlyTotal = 0;
                            // Option B: If you want to count 25th→26th consumption
                            double dailyDelta = currentReading - lastMeterReading;
                            monthlyTotal = (dailyDelta > 0 ? dailyDelta : 0);
                            hasFirstReading = true;
                        }
                        else
                        {
                            // Subsequent days - add delta to cumulative total
                            double dailyDelta = currentReading - lastMeterReading;
                            monthlyTotal += (dailyDelta > 0 ? dailyDelta : 0);
                        }

                        lastMeterReading = currentReading;
                    }
                    // If no reading for this day, monthlyTotal stays the same (carry forward)

                    cumulativeValues.Add(monthlyTotal);
                }

                return cumulativeValues;
            }
        }
        private (string energyColumn, string dateColumn) GetColumnMappings(string tableName)
        {
            // Define column mappings for each table structure
            return tableName switch
            {
                "PQ_ANALYSIS" => ("fldTotalEnergyConsumption", "fldDateRegistered"),
                "PQ_ANALYSIS_U" => ("fldTotalEnergyConsumption", "fldDateRegistered"),
                "PQ_ANALYSIS_B1" => ("fldTotalEnergyConsumption", "fldDateRegistered"),
                "PQ_ANALYSIS_B2" => ("fldTotalEnergyConsumption", "fldDateRegistered"),
                "PQ_ANALYSIS_B3" => ("fldTotalEnergyConsumption", "fldDateRegistered"),
                "PQ_ANALYSIS_B3E" => ("fldTotalEnergyConsumption", "fldDateRegistered"),
                "PQ_ANALYSIS_TC" => ("fldTotalEnergyConsumption", "fldDateRegistered"),
                // Add more mappings as needed
                _ => ("fldTotalEnergyConsumption", "fldDateRegistered")
            };
        }
        [HttpGet]
        public IActionResult GetCurrentMonthDailySystemConsumption2()
        {
            var today = DateTime.Today;
            DateTime startDate, endDate;

            // Compute cutoff range: 26th → 25th
            if (today.Day >= 26)
            {
                // Current cutoff: 26th this month → 25th next month
                startDate = new DateTime(today.Year, today.Month, 26);
                endDate = new DateTime(today.Year, today.Month, 25).AddMonths(1);
            }
            else
            {
                // Current cutoff: 26th last month → 25th this month
                startDate = new DateTime(today.Year, today.Month, 26).AddMonths(-1);
                endDate = new DateTime(today.Year, today.Month, 25);
            }

            // Fetch daily delta data for each building (resets on 26th)
            var building4Prod = GetBuildingDailyDelta("PQ_ANALYSIS", startDate, endDate);
            var building4Util = GetBuildingDailyDelta("PQ_ANALYSIS_U", startDate, endDate);
            var building1 = GetBuildingDailyDelta("PQ_ANALYSIS_B1", startDate, endDate);
            var building2 = GetBuildingDailyDelta("PQ_ANALYSIS_B2", startDate, endDate);
            var building3 = GetBuildingDailyDelta("PQ_ANALYSIS_B3", startDate, endDate);
            var building3e = GetBuildingDailyDelta("PQ_ANALYSIS_B3E", startDate, endDate);
             var building4tc = GetBuildingDailyDelta("PQ_ANALYSIS_TC", startDate, endDate);

            // Generate date labels
            var labels = new List<string>();
            for (int i = 0; i <= (endDate - startDate).Days; i++)
            {
                labels.Add(startDate.AddDays(i).ToString("MM-dd"));
            }

            return Json(new
            {
                labels = labels,
                PQ_ANALYSIS = building4Prod,
                PQ_ANALYSIS_U = building4Util,
                PQ_ANALYSIS_B1 = building1,
                PQ_ANALYSIS_B2 = building2,
                PQ_ANALYSIS_B3 = building3,
                PQ_ANALYSIS_B3E = building3e,
                PQ_ANALYSIS_TC = building4tc   
            }, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });
        }

        private List<double> GetBuildingDailyDelta(string tableName, DateTime startDate, DateTime endDate)
        {
            // Whitelist validation
            var allowedTables = new[] { "PQ_ANALYSIS", "PQ_ANALYSIS_U", "PQ_ANALYSIS_B1", "PQ_ANALYSIS_B2", "PQ_ANALYSIS_B3", "PQ_ANALYSIS_B3E", "PQ_ANALYSIS_TC" };
            if (!allowedTables.Contains(tableName))
                throw new ArgumentException($"Invalid table name: {tableName}");

            string connString = _db.Database.GetDbConnection().ConnectionString;
            var rawReadings = new Dictionary<DateTime, double>();

            var (energyColumn, dateColumn) = GetColumnMappings(tableName);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Get last reading BEFORE start date (for calculating first day's delta)
                string prevDayQuery = $@"
            SELECT TOP 1 {energyColumn} AS EnergyValue
            FROM [dbo].[{tableName}]
            WHERE {dateColumn} < @StartDate
            ORDER BY {dateColumn} DESC";

                double dayBeforeStart = 0;
                using (SqlCommand prevCmd = new SqlCommand(prevDayQuery, conn))
                {
                    prevCmd.Parameters.AddWithValue("@StartDate", startDate);
                    var result = prevCmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        dayBeforeStart = Convert.ToDouble(result);
                    }
                }

                // Get readings within the date range
                string query = $@"
            WITH RankedData AS (
                SELECT CAST({dateColumn} AS DATE) AS RecordDate,
                       {energyColumn} AS EnergyValue,
                       ROW_NUMBER() OVER (
                           PARTITION BY CAST({dateColumn} AS DATE)
                           ORDER BY {dateColumn} DESC
                       ) AS rn
                FROM [dbo].[{tableName}]
                WHERE {dateColumn} >= @StartDate AND {dateColumn} <= @EndDate
            )
            SELECT RecordDate, EnergyValue
            FROM RankedData
            WHERE rn = 1
            ORDER BY RecordDate ASC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var date = Convert.ToDateTime(reader["RecordDate"]).Date;
                            var value = reader["EnergyValue"] != DBNull.Value
                                ? Convert.ToDouble(reader["EnergyValue"])
                                : 0;
                            rawReadings[date] = value;
                        }
                    }
                }

                // Calculate daily deltas (resets on 26th)
                var dailyDeltas = new List<double>();
                double lastMeterReading = dayBeforeStart;
                bool isFirstDay = true;

                for (int i = 0; i <= (endDate - startDate).Days; i++)
                {
                    var currentDate = startDate.AddDays(i);

                    if (rawReadings.TryGetValue(currentDate, out double currentReading))
                    {
                        if (isFirstDay)
                        {
                            // 26th = reset to 0 (or calculate delta from previous day if you want)
                            dailyDeltas.Add(currentReading - lastMeterReading);
                            isFirstDay = false;
                        }
                        else
                        {
                            double delta = currentReading - lastMeterReading;
                            dailyDeltas.Add(delta > 0 ? delta : 0);
                        }

                        lastMeterReading = currentReading;
                    }
                    else
                    {
                        // No data for this day
                        dailyDeltas.Add(0);
                        // Don't update lastMeterReading
                    }
                }

                return dailyDeltas;
            }
        }

        [HttpGet]
        public IActionResult DownloadAllCurrentMonthCsv()
        {
            var data1 = _db.PQ_ANALYSIS
                .Select(x => new { x.fldDateRegistered, x.fldTotalEnergyConsumption });

            var data2 = _db.PQ_ANALYSIS_U
                .Select(x => new { x.fldDateRegistered, x.fldTotalEnergyConsumption });

            var data3 = _db.PQ_ANALYSIS_B1
                .Select(x => new { x.fldDateRegistered, x.fldTotalEnergyConsumption });

            var data4 = _db.PQ_ANALYSIS_B2
                .Select(x => new { x.fldDateRegistered, x.fldTotalEnergyConsumption });   
            
            var data5 = _db.PQ_ANALYSIS_B3
                .Select(x => new { x.fldDateRegistered, x.fldTotalEnergyConsumption });  

            var data6 = _db.PQ_ANALYSIS_B3E
                .Select(x => new { x.fldDateRegistered, x.fldTotalEnergyConsumption });

            var data7 = _db.PQ_ANALYSIS_TC
                .Select(x => new { x.fldDateRegistered, x.fldTotalEnergyConsumption });

            var allData = data1
                .Union(data2)
                .Union(data3)
                .Union(data4)
                .OrderBy(x => x.fldDateRegistered)
                .ToList();

            var csv = new StringBuilder();
            csv.AppendLine("Date,fldTotalEnergyConsumption");

            foreach (var row in allData)
            {
                csv.AppendLine($"{row.fldDateRegistered:yyyy-MM-dd},{row.fldTotalEnergyConsumption}");
            }

            return File(
                Encoding.UTF8.GetBytes(csv.ToString()),
                "text/csv",
                "Dashboard_TotalEnergyConsumption.csv"
            );

        }

        //[HttpGet]
        //public IActionResult DownloadAllCurrentMonthCsv()
        //{
        //    var data = _db.CURRENT_MONTH_NEW
        //        .OrderBy(x => x.fldDateRegistered)
        //        .ToList();

        //    var csv = new StringBuilder();
        //    csv.AppendLine("Date,SANACE_TOTAL,SANUPS_TOTAL,SANMOTION_TOTAL,MOTION_TOTAL,fldTotalEnergyConsumption");

        //    foreach (var row in data)
        //    {
        //        csv.AppendLine($"{row.fldDateRegistered:yyyy-MM-dd HH:mm:ss},{row.SANACE_TOTAL},{row.SANUPS_TOTAL},{row.SANMOTION_TOTAL},{row.MOTION_TOTAL},{row.fldTotalEnergyConsumption}");
        //    }

        //    return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "Dashboard_AllData.csv");
        //}

        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetPQAnalysisData(string type, int interval = 1, string date = null)
        {
            try
            {
                type = (type ?? "current").ToLowerInvariant();
                interval = interval <= 0 ? 1 : interval;

                DateTime startDate, endDate;

                // ===============================
                // ⭐ NEW: If date is selected, override range
                // ===============================
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var selectedDate))
                {
                    startDate = selectedDate.Date;                      // 00:00:00
                    endDate = selectedDate.Date.AddDays(1).AddSeconds(-1); // 23:59:59
                }
                else
                {
                    // ===============================
                    // ORIGINAL BEHAVIOR (UNCHANGED)
                    // ===============================
                    //endDate = DateTime.Now;

                    //// 1–30 mins → last 6 hours
                    //// 60 mins → last 24 hours
                    //int hoursBack = interval >= 60 ? 24 : 6;

                    //startDate = endDate.AddHours(-hoursBack);
                    // ✅ FIXED: Always TODAY only
                    startDate = DateTime.Today;
                    endDate = DateTime.Now;
                }

                // ===============================
                // Fetch data inside date range (UNCHANGED)
                // ===============================
                var query = _db.PQ_ANALYSIS
                    .Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                    .OrderBy(x => x.fldDateRegistered);

                // ===============================
                // Group by interval slot (UNCHANGED)
                // ===============================
                var groupedData = await query
                    .GroupBy(x => new
                    {
                        IntervalSlot = (int)(EF.Functions.DateDiffMinute(startDate, x.fldDateRegistered) / interval)
                    })
                    .Select(g => new
                    {
                        time = startDate.AddMinutes(g.Key.IntervalSlot * interval),

                        phaseA = type == "current" ? g.Average(x => (double?)x.fldCurrentA)
                              : type == "voltage" ? g.Average(x => (double?)x.fldVoltageA)
                              : null,

                        phaseB = type == "current" ? g.Average(x => (double?)x.fldCurrentB)
                              : type == "voltage" ? g.Average(x => (double?)x.fldVoltageB)
                              : null,

                        phaseC = type == "current" ? g.Average(x => (double?)x.fldCurrentC)
                              : type == "voltage" ? g.Average(x => (double?)x.fldVoltageC)
                              : null,

                        value = type == "activepower" ? g.Average(x => (double?)x.fldActivePower) : null
                    })
                    .ToListAsync();

                // ===============================
                // Fill missing intervals with null values
                // ===============================

                // Generate all expected timestamps
                var allTimes = new List<DateTime>();

                for (var t = startDate; t <= endDate; t = t.AddMinutes(interval))
                {
                    allTimes.Add(t);
                }

                // Convert groupedData to dictionary for fast lookup
                var groupedDict = groupedData.ToDictionary(g => g.time, g => g);

                // Build complete time series
                var result = allTimes.Select(time =>
                {
                    if (groupedDict.TryGetValue(time, out var data))
                    {
                        return new
                        {
                            time = time.ToString("o"),
                            data.phaseA,
                            data.phaseB,
                            data.phaseC,
                            data.value
                        };
                    }

                    return new
                    {
                        time = time.ToString("o"),
                        phaseA = (double?)null,
                        phaseB = (double?)null,
                        phaseC = (double?)null,
                        value = (double?)null
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return StatusCode(500, new
                {
                    error = "Failed to retrieve PQ analysis data",
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetPQAnalysisDataU(string type, int interval = 1, string date = null)
        {
            try
            {
                type = (type ?? "current").ToLowerInvariant();
                interval = interval <= 0 ? 1 : interval;

                DateTime startDate, endDate;

                // ===============================
                // ⭐ NEW: If date is selected, override range
                // ===============================
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var selectedDate))
                {
                    startDate = selectedDate.Date;                      // 00:00:00
                    endDate = selectedDate.Date.AddDays(1).AddSeconds(-1); // 23:59:59
                }
                else

                {
                    // ===============================
                    // ORIGINAL BEHAVIOR (UNCHANGED)
                    // ===============================
                    //endDate = DateTime.Now;

                    //// 1–30 mins → last 6 hours
                    //// 60 mins → last 24 hours
                    //int hoursBack = interval >= 60 ? 24 : 6;

                    //startDate = endDate.AddHours(-hoursBack);
                    // ✅ FIXED: Always TODAY only
                    startDate = DateTime.Today;
                    endDate = DateTime.Now;
                }

                // ===============================
                // Fetch data inside date range (UNCHANGED)
                // ===============================
                var query = _db.PQ_ANALYSIS_U
                    .Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                    .OrderBy(x => x.fldDateRegistered);

                // ===============================
                // Group by interval slot (UNCHANGED)
                // ===============================
                var groupedData = await query
                   .GroupBy(x => new
                   {
                       IntervalSlot = (int)(EF.Functions.DateDiffMinute(startDate, x.fldDateRegistered) / interval)
                   })
                   .Select(g => new
                   {
                       time = startDate.AddMinutes(g.Key.IntervalSlot * interval),

                       phaseA = type == "current" ? g.Average(x => (double?)x.fldCurrentA)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageA)
                             : null,

                       phaseB = type == "current" ? g.Average(x => (double?)x.fldCurrentB)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageB)
                             : null,

                       phaseC = type == "current" ? g.Average(x => (double?)x.fldCurrentC)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageC)
                             : null,

                       value = type == "activepower" ? g.Average(x => (double?)x.fldActivePower) : null
                   })
                   .ToListAsync();

                // ===============================
                // Fill missing intervals with null values
                // ===============================

                // Generate all expected timestamps
                var allTimes = new List<DateTime>();

                for (var t = startDate; t <= endDate; t = t.AddMinutes(interval))
                {
                    allTimes.Add(t);
                }

                // Convert groupedData to dictionary for fast lookup
                var groupedDict = groupedData.ToDictionary(g => g.time, g => g);

                // Build complete time series
                var result = allTimes.Select(time =>
                {
                    if (groupedDict.TryGetValue(time, out var data))
                    {
                        return new
                        {
                            time = time.ToString("o"),
                            data.phaseA,
                            data.phaseB,
                            data.phaseC,
                            data.value
                        };
                    }

                    return new
                    {
                        time = time.ToString("o"),
                        phaseA = (double?)null,
                        phaseB = (double?)null,
                        phaseC = (double?)null,
                        value = (double?)null
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return StatusCode(500, new
                {
                    error = "Failed to retrieve PQ analysis data",
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetPQAnalysisDataB1(string type, int interval = 1, string date = null)
        {
            try
            {
                type = (type ?? "current").ToLowerInvariant();
                interval = interval <= 0 ? 1 : interval;

                DateTime startDate, endDate;

                // ===============================
                // ⭐ NEW: If date is selected, override range
                // ===============================
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var selectedDate))
                {
                    startDate = selectedDate.Date;                      // 00:00:00
                    endDate = selectedDate.Date.AddDays(1).AddSeconds(-1); // 23:59:59
                }
                else

                {
                    // ===============================
                    // ORIGINAL BEHAVIOR (UNCHANGED)
                    // ===============================
                    //endDate = DateTime.Now;

                    //// 1–30 mins → last 6 hours
                    //// 60 mins → last 24 hours
                    //int hoursBack = interval >= 60 ? 24 : 6;

                    //startDate = endDate.AddHours(-hoursBack);
                    // ✅ FIXED: Always TODAY only
                    startDate = DateTime.Today;
                    endDate = DateTime.Now;
                }

                // ===============================
                // Fetch data inside date range (UNCHANGED)
                // ===============================
                var query = _db.PQ_ANALYSIS_B1
                    .Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                    .OrderBy(x => x.fldDateRegistered);

                // ===============================
                // Group by interval slot (UNCHANGED)
                // ===============================
                var groupedData = await query
                   .GroupBy(x => new
                   {
                       IntervalSlot = (int)(EF.Functions.DateDiffMinute(startDate, x.fldDateRegistered) / interval)
                   })
                   .Select(g => new
                   {
                       time = startDate.AddMinutes(g.Key.IntervalSlot * interval),

                       phaseA = type == "current" ? g.Average(x => (double?)x.fldCurrentA)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageA)
                             : null,

                       phaseB = type == "current" ? g.Average(x => (double?)x.fldCurrentB)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageB)
                             : null,

                       phaseC = type == "current" ? g.Average(x => (double?)x.fldCurrentC)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageC)
                             : null,

                       value = type == "activepower" ? g.Average(x => (double?)x.fldActivePower) : null
                   })
                   .ToListAsync();

                // ===============================
                // Fill missing intervals with null values
                // ===============================

                // Generate all expected timestamps
                var allTimes = new List<DateTime>();

                for (var t = startDate; t <= endDate; t = t.AddMinutes(interval))
                {
                    allTimes.Add(t);
                }

                // Convert groupedData to dictionary for fast lookup
                var groupedDict = groupedData.ToDictionary(g => g.time, g => g);

                // Build complete time series
                var result = allTimes.Select(time =>
                {
                    if (groupedDict.TryGetValue(time, out var data))
                    {
                        return new
                        {
                            time = time.ToString("o"),
                            data.phaseA,
                            data.phaseB,
                            data.phaseC,
                            data.value
                        };
                    }

                    return new
                    {
                        time = time.ToString("o"),
                        phaseA = (double?)null,
                        phaseB = (double?)null,
                        phaseC = (double?)null,
                        value = (double?)null
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return StatusCode(500, new
                {
                    error = "Failed to retrieve PQ analysis data",
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetPQAnalysisDataB2(string type, int interval = 1, string date = null)
        {
            try
            {
                type = (type ?? "current").ToLowerInvariant();
                interval = interval <= 0 ? 1 : interval;

                DateTime startDate, endDate;

                // ===============================
                // ⭐ NEW: If date is selected, override range
                // ===============================
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var selectedDate))
                {
                    startDate = selectedDate.Date;                      // 00:00:00
                    endDate = selectedDate.Date.AddDays(1).AddSeconds(-1); // 23:59:59
                }
                else

                {
                    // ===============================
                    // ORIGINAL BEHAVIOR (UNCHANGED)
                    // ===============================
                    //endDate = DateTime.Now;

                    //// 1–30 mins → last 6 hours
                    //// 60 mins → last 24 hours
                    //int hoursBack = interval >= 60 ? 24 : 6;

                    //startDate = endDate.AddHours(-hoursBack);
                    // ✅ FIXED: Always TODAY only
                    startDate = DateTime.Today;
                    endDate = DateTime.Now;
                }

                // ===============================
                // Fetch data inside date range (UNCHANGED)
                // ===============================
                var query = _db.PQ_ANALYSIS_B2
                    .Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                    .OrderBy(x => x.fldDateRegistered);

                // ===============================
                // Group by interval slot (UNCHANGED)
                // ===============================
                var groupedData = await query
                   .GroupBy(x => new
                   {
                       IntervalSlot = (int)(EF.Functions.DateDiffMinute(startDate, x.fldDateRegistered) / interval)
                   })
                   .Select(g => new
                   {
                       time = startDate.AddMinutes(g.Key.IntervalSlot * interval),

                       phaseA = type == "current" ? g.Average(x => (double?)x.fldCurrentA)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageA)
                             : null,

                       phaseB = type == "current" ? g.Average(x => (double?)x.fldCurrentB)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageB)
                             : null,

                       phaseC = type == "current" ? g.Average(x => (double?)x.fldCurrentC)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageC)
                             : null,

                       value = type == "activepower" ? g.Average(x => (double?)x.fldActivePower) : null
                   })
                   .ToListAsync();

                // ===============================
                // Fill missing intervals with null values
                // ===============================

                // Generate all expected timestamps
                var allTimes = new List<DateTime>();

                for (var t = startDate; t <= endDate; t = t.AddMinutes(interval))
                {
                    allTimes.Add(t);
                }

                // Convert groupedData to dictionary for fast lookup
                var groupedDict = groupedData.ToDictionary(g => g.time, g => g);

                // Build complete time series
                var result = allTimes.Select(time =>
                {
                    if (groupedDict.TryGetValue(time, out var data))
                    {
                        return new
                        {
                            time = time.ToString("o"),
                            data.phaseA,
                            data.phaseB,
                            data.phaseC,
                            data.value
                        };
                    }

                    return new
                    {
                        time = time.ToString("o"),
                        phaseA = (double?)null,
                        phaseB = (double?)null,
                        phaseC = (double?)null,
                        value = (double?)null
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return StatusCode(500, new
                {
                    error = "Failed to retrieve PQ analysis data",
                    message = ex.Message
                });
            }
        }
                 
        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetPQAnalysisDataB3(string type, int interval = 1, string date = null)
        {
            try
            {
                type = (type ?? "current").ToLowerInvariant();
                interval = interval <= 0 ? 1 : interval;

                DateTime startDate, endDate;

                // ===============================
                // ⭐ NEW: If date is selected, override range
                // ===============================
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var selectedDate))
                {
                    startDate = selectedDate.Date;                      // 00:00:00
                    endDate = selectedDate.Date.AddDays(1).AddSeconds(-1); // 23:59:59
                }
                else

                {
                    // ===============================
                    // ORIGINAL BEHAVIOR (UNCHANGED)
                    // ===============================
                    //endDate = DateTime.Now;

                    //// 1–30 mins → last 6 hours
                    //// 60 mins → last 24 hours
                    //int hoursBack = interval >= 60 ? 24 : 6;

                    //startDate = endDate.AddHours(-hoursBack);
                    // ✅ FIXED: Always TODAY only
                    startDate = DateTime.Today;
                    endDate = DateTime.Now;
                }

                // ===============================
                // Fetch data inside date range (UNCHANGED)
                // ===============================
                var query = _db.PQ_ANALYSIS_B3
                    .Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                    .OrderBy(x => x.fldDateRegistered);

                // ===============================
                // Group by interval slot (UNCHANGED)
                // ===============================
                var groupedData = await query
                   .GroupBy(x => new
                   {
                       IntervalSlot = (int)(EF.Functions.DateDiffMinute(startDate, x.fldDateRegistered) / interval)
                   })
                   .Select(g => new
                   {
                       time = startDate.AddMinutes(g.Key.IntervalSlot * interval),

                       phaseA = type == "current" ? g.Average(x => (double?)x.fldCurrentA)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageA)
                             : null,

                       phaseB = type == "current" ? g.Average(x => (double?)x.fldCurrentB)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageB)
                             : null,

                       phaseC = type == "current" ? g.Average(x => (double?)x.fldCurrentC)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageC)
                             : null,

                       value = type == "activepower" ? g.Average(x => (double?)x.fldActivePower) : null
                   })
                   .ToListAsync();

                // ===============================
                // Fill missing intervals with null values
                // ===============================

                // Generate all expected timestamps
                var allTimes = new List<DateTime>();

                for (var t = startDate; t <= endDate; t = t.AddMinutes(interval))
                {
                    allTimes.Add(t);
                }

                // Convert groupedData to dictionary for fast lookup
                var groupedDict = groupedData.ToDictionary(g => g.time, g => g);

                // Build complete time series
                var result = allTimes.Select(time =>
                {
                    if (groupedDict.TryGetValue(time, out var data))
                    {
                        return new
                        {
                            time = time.ToString("o"),
                            data.phaseA,
                            data.phaseB,
                            data.phaseC,
                            data.value
                        };
                    }

                    return new
                    {
                        time = time.ToString("o"),
                        phaseA = (double?)null,
                        phaseB = (double?)null,
                        phaseC = (double?)null,
                        value = (double?)null
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return StatusCode(500, new
                {
                    error = "Failed to retrieve PQ analysis data",
                    message = ex.Message
                });
            }
        }
                          
        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetPQAnalysisDataB3E(string type, int interval = 1, string date = null)
        {
            try
            {
                type = (type ?? "current").ToLowerInvariant();
                interval = interval <= 0 ? 1 : interval;

                DateTime startDate, endDate;

                // ===============================
                // ⭐ NEW: If date is selected, override range
                // ===============================
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var selectedDate))
                {
                    startDate = selectedDate.Date;                      // 00:00:00
                    endDate = selectedDate.Date.AddDays(1).AddSeconds(-1); // 23:59:59
                }
                else

                {
                    // ===============================
                    // ORIGINAL BEHAVIOR (UNCHANGED)
                    // ===============================
                    //endDate = DateTime.Now;

                    //// 1–30 mins → last 6 hours
                    //// 60 mins → last 24 hours
                    //int hoursBack = interval >= 60 ? 24 : 6;

                    //startDate = endDate.AddHours(-hoursBack);
                    // ✅ FIXED: Always TODAY only
                    startDate = DateTime.Today;
                    endDate = DateTime.Now;
                }

                // ===============================
                // Fetch data inside date range (UNCHANGED)
                // ===============================
                var query = _db.PQ_ANALYSIS_B3E
                    .Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                    .OrderBy(x => x.fldDateRegistered);

                // ===============================
                // Group by interval slot (UNCHANGED)
                // ===============================
                var groupedData = await query
                   .GroupBy(x => new
                   {
                       IntervalSlot = (int)(EF.Functions.DateDiffMinute(startDate, x.fldDateRegistered) / interval)
                   })
                   .Select(g => new
                   {
                       time = startDate.AddMinutes(g.Key.IntervalSlot * interval),

                       phaseA = type == "current" ? g.Average(x => (double?)x.fldCurrentA)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageA)
                             : null,

                       phaseB = type == "current" ? g.Average(x => (double?)x.fldCurrentB)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageB)
                             : null,

                       phaseC = type == "current" ? g.Average(x => (double?)x.fldCurrentC)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageC)
                             : null,

                       value = type == "activepower" ? g.Average(x => (double?)x.fldActivePower) : null
                   })
                   .ToListAsync();

                // ===============================
                // Fill missing intervals with null values
                // ===============================

                // Generate all expected timestamps
                var allTimes = new List<DateTime>();

                for (var t = startDate; t <= endDate; t = t.AddMinutes(interval))
                {
                    allTimes.Add(t);
                }

                // Convert groupedData to dictionary for fast lookup
                var groupedDict = groupedData.ToDictionary(g => g.time, g => g);

                // Build complete time series
                var result = allTimes.Select(time =>
                {
                    if (groupedDict.TryGetValue(time, out var data))
                    {
                        return new
                        {
                            time = time.ToString("o"),
                            data.phaseA,
                            data.phaseB,
                            data.phaseC,
                            data.value
                        };
                    }

                    return new
                    {
                        time = time.ToString("o"),
                        phaseA = (double?)null,
                        phaseB = (double?)null,
                        phaseC = (double?)null,
                        value = (double?)null
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return StatusCode(500, new
                {
                    error = "Failed to retrieve PQ analysis data",
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        [Produces("application/json")]
        public async Task<IActionResult> GetPQAnalysisDataB4TC(string type, int interval = 1, string date = null)
        {
            try
            {
                type = (type ?? "current").ToLowerInvariant();
                interval = interval <= 0 ? 1 : interval;

                DateTime startDate, endDate;

                // ===============================
                // ⭐ NEW: If date is selected, override range
                // ===============================
                if (!string.IsNullOrEmpty(date) && DateTime.TryParse(date, out var selectedDate))
                {
                    startDate = selectedDate.Date;                      // 00:00:00
                    endDate = selectedDate.Date.AddDays(1).AddSeconds(-1); // 23:59:59
                }
                else

                {
                    // ===============================
                    // ORIGINAL BEHAVIOR (UNCHANGED)
                    // ===============================
                    //endDate = DateTime.Now;

                    //// 1–30 mins → last 6 hours
                    //// 60 mins → last 24 hours
                    //int hoursBack = interval >= 60 ? 24 : 6;

                    //startDate = endDate.AddHours(-hoursBack);
                    // ✅ FIXED: Always TODAY only
                    startDate = DateTime.Today;
                    endDate = DateTime.Now;
                }

                // ===============================
                // Fetch data inside date range (UNCHANGED)
                // ===============================
                var query = _db.PQ_ANALYSIS_TC
                    .Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                    .OrderBy(x => x.fldDateRegistered);

                // ===============================
                // Group by interval slot (UNCHANGED)
                // ===============================
                var groupedData = await query
                   .GroupBy(x => new
                   {
                       IntervalSlot = (int)(EF.Functions.DateDiffMinute(startDate, x.fldDateRegistered) / interval)
                   })
                   .Select(g => new
                   {
                       time = startDate.AddMinutes(g.Key.IntervalSlot * interval),

                       phaseA = type == "current" ? g.Average(x => (double?)x.fldCurrentA)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageA)
                             : null,

                       phaseB = type == "current" ? g.Average(x => (double?)x.fldCurrentB)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageB)
                             : null,

                       phaseC = type == "current" ? g.Average(x => (double?)x.fldCurrentC)
                             : type == "voltage" ? g.Average(x => (double?)x.fldVoltageC)
                             : null,

                       value = type == "activepower" ? g.Average(x => (double?)x.fldActivePower) : null
                   })
                   .ToListAsync();

                // ===============================
                // Fill missing intervals with null values
                // ===============================

                // Generate all expected timestamps
                var allTimes = new List<DateTime>();

                for (var t = startDate; t <= endDate; t = t.AddMinutes(interval))
                {
                    allTimes.Add(t);
                }

                // Convert groupedData to dictionary for fast lookup
                var groupedDict = groupedData.ToDictionary(g => g.time, g => g);

                // Build complete time series
                var result = allTimes.Select(time =>
                {
                    if (groupedDict.TryGetValue(time, out var data))
                    {
                        return new
                        {
                            time = time.ToString("o"),
                            data.phaseA,
                            data.phaseB,
                            data.phaseC,
                            data.value
                        };
                    }

                    return new
                    {
                        time = time.ToString("o"),
                        phaseA = (double?)null,
                        phaseB = (double?)null,
                        phaseC = (double?)null,
                        value = (double?)null
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);

                return StatusCode(500, new
                {
                    error = "Failed to retrieve PQ analysis data",
                    message = ex.Message
                });
            }
        }

        // Generic helper method that works with any PQ analysis type
private List<T> AggregateByTimeScale<T>(List<T> data, int scaleMinutes) where T : class, new()
{
    if (data == null || !data.Any()) return data;
    
    // Use reflection to get/set properties dynamically
    var properties = typeof(T).GetProperties();
    var dateProp = properties.FirstOrDefault(p => p.Name == "fldDateRegistered");
    
    if (dateProp == null) return data;

    return data
        .GroupBy(x => 
        {
            var date = (DateTime)dateProp.GetValue(x);
            return new DateTime(
                date.Year,
                date.Month,
                date.Day,
                date.Hour,
                (date.Minute / scaleMinutes) * scaleMinutes,
                0);
        })
        .Select(g => 
        {
            var result = new T();
            dateProp.SetValue(result, g.Key);
            
            // Average all numeric properties
            foreach (var prop in properties.Where(p => 
                p.Name.StartsWith("fldCurrent") || 
                p.Name.StartsWith("fldVoltage") || 
                p.Name == "fldActivePower"))
            {
                var values = g.Select(x => (double?)prop.GetValue(x)).Where(v => v.HasValue);
                if (values.Any())
                {
                    prop.SetValue(result, values.Average());
                }
            }
            
            return result;
        })
        .OrderBy(x => dateProp.GetValue(x))
        .ToList();
}

        [HttpGet]
public async Task<IActionResult> ExportPQAnalysisExcel(
    string type = "current",
    string values = "current,voltage",
    string fromDate = null,
    string toDate = null,
    int scale = 1)
{
    type = (type ?? "current").ToLowerInvariant();
    var valueList = values.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(v => v.Trim().ToLowerInvariant())
                        .ToList();

    DateTime startDate = !string.IsNullOrEmpty(fromDate) ? DateTime.Parse(fromDate) : DateTime.Today;
    DateTime endDate = !string.IsNullOrEmpty(toDate) ? DateTime.Parse(toDate) : DateTime.Today;

    // Fetch raw data from all 7 buildings
    var pq = await _db.PQ_ANALYSIS.Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                                .OrderBy(x => x.fldDateRegistered).ToListAsync();
    var pqu = await _db.PQ_ANALYSIS_U.Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                                    .OrderBy(x => x.fldDateRegistered).ToListAsync();
    var pqb1 = await _db.PQ_ANALYSIS_B1.Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                                        .OrderBy(x => x.fldDateRegistered).ToListAsync();
    var pqb2 = await _db.PQ_ANALYSIS_B2.Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                                        .OrderBy(x => x.fldDateRegistered).ToListAsync();
    var pqb3 = await _db.PQ_ANALYSIS_B3.Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                                        .OrderBy(x => x.fldDateRegistered).ToListAsync();
    var pqb4 = await _db.PQ_ANALYSIS_B3E.Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                                        .OrderBy(x => x.fldDateRegistered).ToListAsync();
    var pqb4tc = await _db.PQ_ANALYSIS_TC.Where(x => x.fldDateRegistered >= startDate && x.fldDateRegistered <= endDate)
                                        .OrderBy(x => x.fldDateRegistered).ToListAsync();                                    

    // Apply time scale aggregation
    if (scale > 1)
    {
        pq = AggregateByTimeScale(pq, scale);
        pqu = AggregateByTimeScale(pqu, scale);
        pqb1 = AggregateByTimeScale(pqb1, scale);
        pqb2 = AggregateByTimeScale(pqb2, scale);
        pqb3 = AggregateByTimeScale(pqb3, scale);
        pqb4 = AggregateByTimeScale(pqb4, scale);
        pqb4tc = AggregateByTimeScale(pqb4tc, scale);
    }

    // Calculate maxRows AFTER aggregation
    int maxRows = new[] { pq.Count, pqu.Count, pqb1.Count, pqb2.Count, pqb3.Count, pqb4.Count, pqb4tc.Count }.Max();

    using (var package = new ExcelPackage())
    {
        var worksheet = package.Workbook.Worksheets.Add("PQ Analysis");

        bool hasCurrent = valueList.Contains("current");
        bool hasVoltage = valueList.Contains("voltage");
        bool hasActivePower = valueList.Contains("activepower");

        // Calculate columns per building based on selection
        int colsPerBuilding = 0;
        if (hasCurrent) colsPerBuilding += 3;
        if (hasVoltage) colsPerBuilding += 3;
        if (hasActivePower) colsPerBuilding += 1;

        // ✅ FIXED: Array size changed from 6 to 7
        int currentCol = 2;
        int[] buildingStartCols = new int[7];  // Changed from [6] to [7]
        for (int b = 0; b < 7; b++)  // Loop to 7
        {
            buildingStartCols[b] = currentCol;
            currentCol += colsPerBuilding + 1;
        }

        // ===============================
        // ROW 1: Building Names
        // ===============================
        worksheet.Cells[1, 1].Value = "Time";
        worksheet.Cells[1, 1].Style.Font.Bold = true;
        worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

        // ✅ FIXED: Added 7th building name and color
        string[] buildingNames = { 
            "BUILDING 4 PROD", 
            "BUILDING 4 UTIL", 
            "BUILDING 1", 
            "BUILDING 2", 
            "BUILDING 3", 
            "BUILDING 3E",
            "BUILDING TC"  // Added 7th building name
        };
        
        System.Drawing.Color[] buildingColors = { 
            System.Drawing.Color.LightBlue, 
            System.Drawing.Color.LightGreen, 
            System.Drawing.Color.LightYellow,
            System.Drawing.Color.LightCoral, 
            System.Drawing.Color.LightPink, 
            System.Drawing.Color.LightGray,
            System.Drawing.Color.LightCyan  // Added 7th color
        };

        // ✅ FIXED: Loop to 7
        for (int b = 0; b < 7; b++)
        {
            int startCol = buildingStartCols[b];
            int endCol = startCol + colsPerBuilding - 1;
            worksheet.Cells[1, startCol, 1, endCol].Merge = true;
            worksheet.Cells[1, startCol, 1, endCol].Value = buildingNames[b];
            worksheet.Cells[1, startCol, 1, endCol].Style.Font.Bold = true;
            worksheet.Cells[1, startCol, 1, endCol].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[1, startCol, 1, endCol].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[1, startCol, 1, endCol].Style.Fill.BackgroundColor.SetColor(buildingColors[b]);
        }

        // ===============================
        // ROW 2: Main Power
        // ===============================
        worksheet.Cells[2, 1].Value = "";
        
        // ✅ FIXED: Loop to 7 (was 6)
        for (int b = 0; b < 7; b++)
        {
            int startCol = buildingStartCols[b];
            int endCol = startCol + colsPerBuilding - 1;
            worksheet.Cells[2, startCol, 2, endCol].Merge = true;
            worksheet.Cells[2, startCol, 2, endCol].Value = "Main Power";
            worksheet.Cells[2, startCol, 2, endCol].Style.Font.Bold = true;
            worksheet.Cells[2, startCol, 2, endCol].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[2, startCol, 2, endCol].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[2, startCol, 2, endCol].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightSteelBlue);
        }

        // ===============================
        // ROW 3: Phase Labels
        // ===============================
        worksheet.Cells[3, 1].Value = "";

        // ✅ FIXED: Loop to 7
        for (int b = 0; b < 7; b++)
        {
            int col = buildingStartCols[b];
            
            if (hasCurrent)
            {
                worksheet.Cells[3, col].Value = "PQ Phase A(C)";
                worksheet.Cells[3, col + 1].Value = "PQ Phase B(C)";
                worksheet.Cells[3, col + 2].Value = "PQ Phase C(C)";
                col += 3;
            }
            
            if (hasVoltage)
            {
                worksheet.Cells[3, col].Value = "PQ Phase A(V)";
                worksheet.Cells[3, col + 1].Value = "PQ Phase B(V)";
                worksheet.Cells[3, col + 2].Value = "PQ Phase C(V)";
                col += 3;
            }
            
            if (hasActivePower)
            {
                worksheet.Cells[3, col].Value = "Actual Energy";
                col += 1;
            }

            for (int c = buildingStartCols[b]; c < col; c++)
            {
                worksheet.Cells[3, c].Style.Font.Bold = true;
                worksheet.Cells[3, c].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }
        }

        // ===============================
        // ROW 4+: Data Rows
        // ===============================
        int currentRow = 4;
        for (int i = 0; i < maxRows; i++)
        {
            var left = i < pq.Count ? pq[i] : null;
            var right = i < pqu.Count ? pqu[i] : null;
            var right2 = i < pqb1.Count ? pqb1[i] : null;
            var right3 = i < pqb2.Count ? pqb2[i] : null;
            var right4 = i < pqb3.Count ? pqb3[i] : null;
            var right5 = i < pqb4.Count ? pqb4[i] : null;
            var right6 = i < pqb4tc.Count ? pqb4tc[i] : null;

            worksheet.Cells[currentRow, 1].Value = left?.fldDateRegistered;
            worksheet.Cells[currentRow, 1].Style.Numberformat.Format = "yyyy-MM-dd HH:mm:ss";

            void WriteBuildingData(int startCol, dynamic data)
            {
                int col = startCol;
                
                if (hasCurrent)
                {
                    worksheet.Cells[currentRow, col].Value = data?.fldCurrentA;
                    worksheet.Cells[currentRow, col].Style.Numberformat.Format = "0.00";
                    worksheet.Cells[currentRow, col + 1].Value = data?.fldCurrentB;
                    worksheet.Cells[currentRow, col + 1].Style.Numberformat.Format = "0.00";
                    worksheet.Cells[currentRow, col + 2].Value = data?.fldCurrentC;
                    worksheet.Cells[currentRow, col + 2].Style.Numberformat.Format = "0.00";
                    col += 3;
                }

                if (hasVoltage)
                {
                    worksheet.Cells[currentRow, col].Value = data?.fldVoltageA;
                    worksheet.Cells[currentRow, col].Style.Numberformat.Format = "0.00";
                    worksheet.Cells[currentRow, col + 1].Value = data?.fldVoltageB;
                    worksheet.Cells[currentRow, col + 1].Style.Numberformat.Format = "0.00";
                    worksheet.Cells[currentRow, col + 2].Value = data?.fldVoltageC;
                    worksheet.Cells[currentRow, col + 2].Style.Numberformat.Format = "0.00";
                    col += 3;
                }

                if (hasActivePower)
                {
                    worksheet.Cells[currentRow, col].Value = data?.fldActivePower;
                    worksheet.Cells[currentRow, col].Style.Numberformat.Format = "0.00";
                }
            }

            // ✅ All 7 buildings
            WriteBuildingData(buildingStartCols[0], left);      // PROD
            WriteBuildingData(buildingStartCols[1], right);   // UTIL
            WriteBuildingData(buildingStartCols[2], right2);  // B1
            WriteBuildingData(buildingStartCols[3], right3);  // B2
            WriteBuildingData(buildingStartCols[4], right4);  // B3
            WriteBuildingData(buildingStartCols[5], right5);  // B3E
            WriteBuildingData(buildingStartCols[6], right6);  // TC

            currentRow++;
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

        var metrics = string.Join("-", valueList);
        var filename = $"PQAnalysis_{metrics}_{DateTime.Now:yyyyMMdd}.xlsx";
        var stream = new MemoryStream();
        package.SaveAs(stream);
        stream.Position = 0;

        return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", filename);
    }
}

        // main page  →  wrapper
        public async Task<IActionResult> VoltageSummary()
        {
            var vm = new VoltageSummaryData
            {
                WeeklyStats = await GetVoltageSummaryDataAsync("PQ_ANALYSIS"),
                EventLog = await _db.AlertData
                                    .Where(a => a.fldSubject.Contains("Building"))
                                    .Take(200)           // ← Unang kukuha ng 200 records (random)
                                    .OrderByDescending(a => a.fldTimestamp)  // ← Then saka i-sort
                                    .ToListAsync()
            };
            return View(vm);                       // <-- main view gets wrapper
        }

        // ajax call  →  plain list
        [HttpGet]
        public async Task<IActionResult> GetVoltageSummaryData(string table = "PQ_ANALYSIS")
        {
            List<WeeklyVoltageStatsData> data = await GetVoltageSummaryDataAsync(table);
            return PartialView("~/Views/PowerMonitoring/Tabs/voltagesummaryutil.cshtml", data);
        }
        private async Task<List<WeeklyVoltageStatsData>> GetVoltageSummaryDataAsync(string tableName)
        {
            var weeklyData = new List<WeeklyVoltageStatsData>();
            string query = $@"
                WITH WeeklyData AS (
                    SELECT
                        DATEPART(YEAR, fldDateRegistered) AS Year,
                        DATEPART(WEEK, fldDateRegistered) AS Week,
                        MIN(fldVoltageA) AS MinVoltageA,
                        AVG(fldVoltageA) AS AvgVoltageA,
                        MAX(fldVoltageA) AS MaxVoltageA,
                        MIN(fldVoltageB) AS MinVoltageB,
                        AVG(fldVoltageB) AS AvgVoltageB,
                        MAX(fldVoltageB) AS MaxVoltageB,
                        MIN(fldVoltageC) AS MinVoltageC,
                        AVG(fldVoltageC) AS AvgVoltageC,
                        MAX(fldVoltageC) AS MaxVoltageC
                    FROM [db_PowerMonitoring].[dbo].[{tableName}]
                    GROUP BY DATEPART(YEAR, fldDateRegistered), DATEPART(WEEK, fldDateRegistered)
                )
                SELECT * FROM WeeklyData ORDER BY Year, Week;
            ";

            using (var conn = new SqlConnection(_db.Database.GetDbConnection().ConnectionString))
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand(query, conn))
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        weeklyData.Add(new WeeklyVoltageStatsData
                        {
                            Year = reader.GetInt32(0),
                            Week = reader.GetInt32(1),
                            MinVoltageA = reader.GetDouble(2),
                            AvgVoltageA = reader.GetDouble(3),
                            MaxVoltageA = reader.GetDouble(4),
                            MinVoltageB = reader.GetDouble(5),
                            AvgVoltageB = reader.GetDouble(6),
                            MaxVoltageB = reader.GetDouble(7),
                            MinVoltageC = reader.GetDouble(8),
                            AvgVoltageC = reader.GetDouble(9),
                            MaxVoltageC = reader.GetDouble(10)
                        });
                    }
                }
            }

            return weeklyData;
        }
        // overload used by the original LoadTab call
        private Task<List<WeeklyVoltageStatsData>> GetVoltageSummaryDataAsync()
            => GetVoltageSummaryDataAsync("PQ_ANALYSIS");
    }
}