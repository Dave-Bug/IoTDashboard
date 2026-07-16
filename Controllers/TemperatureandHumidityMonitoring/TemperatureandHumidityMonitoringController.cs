using System.Globalization;
using IoT_Engineering_Dashboard.Data;
using IoT_Engineering_Dashboard.Models.Temperature;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace IoT_Engineering_Dashboard.Controllers.TemperatureandHumidityMonitoring
{
    public class TemperatureandHumidityMonitoringController : Controller
    {
        private readonly TemperatureandHumidityMonitoringDbContextParameters _context;

        public TemperatureandHumidityMonitoringController(
            TemperatureandHumidityMonitoringDbContextParameters context)
        {
            _context = context;
        }

        public IActionResult TempandHumidityBuilding3()
        {
            return LoadTemperaturePage(
                tempPrefix: "TH-B3-F2-",
                acuPrefixes: new List<string> { "PAC2-", "PAC3-" },
                viewName: "TempandHumidityBuilding3"
            );
        }

        public IActionResult TempandHumidityBuilding2f1()
        {
            return LoadTemperaturePage(
                tempPrefix: "TH-B2-F1-",
                acuPrefixes: new List<string> { "AC 1-" },
                viewName: "TempandHumidityBuilding2f1"
            );
        }

        private IActionResult LoadTemperaturePage(
            string tempPrefix,
            List<string> acuPrefixes,
            string viewName)
        {
            // 📊 1. Fetch Ambient Environment Devices
            var deviceData = _context.TempMonitor
                .Where(x => x.fldDevice != null && x.fldDevice.Trim().StartsWith(tempPrefix.Trim()))
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .SelectMany(g => g.OrderByDescending(x => x.fldCreatedAt).Take(10))
                .OrderBy(x => x.fldCreatedAt)
                .ToList();

            var devices = deviceData
                .Select(x => x.fldDevice)
                .Distinct()
                .OrderBy(d =>
                {
                    var lastPart = d?.Split('-').LastOrDefault();
                    return int.TryParse(lastPart, out var n) ? n : int.MaxValue;
                })
                .ToList();

            var latestData = _context.TempMonitor
                .Where(x => x.fldDevice != null && x.fldDevice.Trim().StartsWith(tempPrefix.Trim()))
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).FirstOrDefault())
                .Where(x => x != null)
                .ToDictionary(x => x!.fldDevice!, x => x!);

            // 📊 2. Fetch Live ACU Telemetry Log Points
            var acuCombinedData = _context.AcuCurTempHum
                .Where(x => x.fldDevice != null && acuPrefixes.Any(prefix => x.fldDevice.Trim().StartsWith(prefix.Trim())))
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .SelectMany(g => g.OrderByDescending(x => x.fldCreatedAt).Take(20))
                .OrderBy(x => x.fldCreatedAt)
                .ToList();
            var acuRegistrationObjects = _context.ACURegistrations
                .Where(x => x.fldAcuDevice != null && acuPrefixes.Any(prefix => x.fldAcuDevice.Trim().StartsWith(prefix.Trim())))
                .AsEnumerable()
                .ToList();
                        // ⏱️ 3. OPTIMIZATION: Pull full objects from ACURegistrations directly to expose fldStartTime & fldEndTime
            var acuUnits = acuCombinedData
                .Select(x => x.fldDevice!.Trim())
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var acuLatestData = acuCombinedData
                .Where(x => !string.IsNullOrWhiteSpace(x.fldDevice))
                .GroupBy(x => x.fldDevice!.Trim())
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).FirstOrDefault())
                .Where(x => x != null)
                .ToDictionary(x => x!.fldDevice!.Trim(), x => x!);

            var acuRelayLatest = _context.AcuRelay
                .Where(x => x.fldDevice != null && acuPrefixes.Any(prefix => x.fldDevice.Trim().StartsWith(prefix.Trim())))
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).First())
                .ToDictionary(x => x.fldDevice!.Trim(), x => x);

            var temps = acuCombinedData
                .Select(x => (double)(x.fldTemperature ?? 0m))
                .Where(t => t != 0)
                .ToList();

            var hums = acuCombinedData
                .Select(x => (double)(x.fldHumidity ?? 0m))
                .Where(h => h != 0)
                .ToList();

               
            var acuSchedules = acuRegistrationObjects
            .GroupBy(x => x.fldAcuDevice!.Trim())
            .ToDictionary(g => g.Key, g => g.First());

            // 🌟 4. Package for View Extraction
            ViewBag.AcuSchedules = acuSchedules; // New addition
            ViewBag.Devices = devices;
            ViewBag.LatestData = latestData;
            ViewBag.AcuUnits = acuUnits; // Populates full object model arrays
            ViewBag.AcuLatestData = acuLatestData;
            ViewBag.AcuDataForCharts = acuCombinedData;
            ViewBag.AcuCurrentUnits = acuUnits;
            ViewBag.AcuCurrentLatest = acuLatestData;
            ViewBag.AcuCurrentData = acuCombinedData;
            ViewBag.AcuRelayLatest = acuRelayLatest;
            ViewBag.AvgTemp = temps.Any() ? temps.Average() : 0;
            ViewBag.AvgHum = hums.Any() ? hums.Average() : 0;
            ViewBag.AcuScheduleUnits = acuRegistrationObjects
            .Select(x => x.fldAcuDevice!.Trim())
            .Distinct()
            .OrderBy(x => x)
            .ToList();

            return View(viewName, deviceData);
        }

        [HttpGet]
        public IActionResult GetAcuData(string? acuPrefix = null)
        {
            var query = _context.AcuCurTempHum.AsQueryable();
            if (!string.IsNullOrEmpty(acuPrefix))
            {
                query = query.Where(x => x.fldDevice != null && x.fldDevice.Trim().StartsWith(acuPrefix.Trim()));
            }

            var acuData = query
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .SelectMany(g => g.OrderByDescending(x => x.fldCreatedAt).Take(20))
                .OrderBy(x => x.fldCreatedAt)
                .ToList();

            var devices = acuData.Select(x => x.fldDevice).Distinct().ToList();
            var result = devices.ToDictionary(
                d => d!,
                d => new
                {
                    labels = acuData.Where(x => x.fldDevice == d).Select(x => x.fldCreatedAt.ToString("HH:mm")),
                    temp = acuData.Where(x => x.fldDevice == d).Select(x => (double)(x.fldTemperature ?? 0m)),
                    hum  = acuData.Where(x => x.fldDevice == d).Select(x => (double)(x.fldHumidity ?? 0m))
                }
            );
            return Json(result);
        }

        [HttpGet]
        public IActionResult GetAcuCurrentData()
        {
            var data = _context.AcuCurTempHum
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .SelectMany(g => g.OrderByDescending(x => x.fldCreatedAt).Take(20))
                .OrderBy(x => x.fldCreatedAt)
                .ToList();

            var devices = data.Select(x => x.fldDevice).Distinct().ToList();
            var result = devices.ToDictionary(
                d => d!,
                d => new
                {
                    labels = data.Where(x => x.fldDevice == d).Select(x => x.fldCreatedAt.ToString("HH:mm")),
                    compressor1 = data.Where(x => x.fldDevice == d).Select(x => double.TryParse(x.fldCompressor1, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0),
                    compressor2 = data.Where(x => x.fldDevice == d).Select(x => double.TryParse(x.fldCompressor2, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0),
                    compressor3 = data.Where(x => x.fldDevice == d).Select(x => double.TryParse(x.fldCompressor3, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0),
                    indoorFan   = data.Where(x => x.fldDevice == d).Select(x => double.TryParse(x.fldIndoorFan,   NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0),
                    outdoorFan1 = data.Where(x => x.fldDevice == d).Select(x => double.TryParse(x.fldOutdoorFan1, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0),
                    outdoorFan2 = data.Where(x => x.fldDevice == d).Select(x => double.TryParse(x.fldOutdoorFan2, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0)
                }
            );
            return Json(result);
        }

        [HttpGet]
        public IActionResult GetAcuMode(string device)
        {
            var relayRecord = _context.AcuRelay
                .Where(x => x.fldDevice == device)
                .OrderByDescending(x => x.fldCreatedAt)
                .FirstOrDefault();

            if (relayRecord == null)
            {
                return Json(new { fldFan = 0, fldCool = 0, fldOn = 0 });
            }

            return Json(new
            {
                fldFan = relayRecord.fldFan,
                fldCool = relayRecord.fldCool,
                fldOn = relayRecord.fldOn
            });
        }

        [HttpGet]
        public IActionResult GetAcuLatestData(string? acuPrefix = null)
        {
            var combinedQuery = _context.AcuCurTempHum.AsQueryable();
            if (!string.IsNullOrEmpty(acuPrefix))
            {
                combinedQuery = combinedQuery.Where(x => x.fldDevice != null && x.fldDevice.Trim().StartsWith(acuPrefix.Trim()));
            }

            var latestCombined = combinedQuery
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).First())
                .ToDictionary(x => x.fldDevice!.Trim(), x => x);

            var relayQuery = _context.AcuRelay.AsQueryable();
            if (!string.IsNullOrEmpty(acuPrefix))
            {
                relayQuery = relayQuery.Where(x => x.fldDevice != null && x.fldDevice.Trim().StartsWith(acuPrefix.Trim()));
            }

            var latestRelay = relayQuery
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).First())
                .ToDictionary(x => x.fldDevice!.Trim(), x => x);

            var allDevices = latestCombined.Keys.Union(latestRelay.Keys).Distinct();

            var result = allDevices.ToDictionary(
                device => device,
                device =>
                {
                    latestCombined.TryGetValue(device, out var c);
                    latestRelay.TryGetValue(device, out var r);

                    return new
                    {
                        fldFan = r?.fldFan,
                        fldCool = r?.fldCool,
                        fldOn = r?.fldOn,
                        fldTemperature = c?.fldTemperature,
                        fldHumidity = c?.fldHumidity
                    };
                }
            );

            return Json(result);
        }

        [HttpGet]
        public IActionResult GetDeviceChartData(string device)
        {
            if (string.IsNullOrEmpty(device))
            {
                return Json(new { labels = new List<string>(), temp = new List<double>(), hum = new List<double>() });
            }

            var chartData = _context.TempMonitor
                .Where(x => x.fldDevice == device)
                .AsEnumerable()
                .OrderByDescending(x => x.fldCreatedAt)
                .Take(10)
                .OrderBy(x => x.fldCreatedAt)
                .ToList();

            var result = new
            {
                labels = chartData.Select(x => x.fldCreatedAt.ToString("HH:mm")).ToList(),
                temp = chartData.Select(x => (double)(x.fldTemperature ?? 0m)).ToList(),
                hum = chartData.Select(x => (double)(x.fldHumidity ?? 0m)).ToList()
            };

            return Json(result);
        }

        [HttpGet]
        public IActionResult GetRaspiId(string acuDevice)
        {
            try
            {
                if (string.IsNullOrEmpty(acuDevice))
                {
                    return BadRequest(new { message = "Device parameter is missing." });
                }

                string cleanIncoming = acuDevice.Replace(" ", "").Trim();

                var registration = _context.ACURegistrations
                    .AsEnumerable()
                    .Where(x => x.fldAcuDevice != null && 
                                x.fldAcuDevice.Replace(" ", "").Trim().Equals(cleanIncoming, StringComparison.OrdinalIgnoreCase))
                    .Select(x => new { x.fldRaspiID })
                    .FirstOrDefault();

                if (registration == null)
                {
                    return Json(new { fldRaspiID = "" });
                }

                return Json(registration);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetLatestDeviceData()
        {
            var latestData = _context.TempMonitor
                .AsEnumerable()
                .GroupBy(x => x.fldDevice)
                .Select(g => g.OrderByDescending(x => x.fldCreatedAt).FirstOrDefault())
                .Where(x => x != null && x.fldDevice != null)
                .ToDictionary(
                    x => x!.fldDevice!, 
                    x => new {
                        fldTemperature = x.fldTemperature,
                        fldHumidity = x.fldHumidity,
                        fldStatus = "Normal",
                        time = x.fldCreatedAt.ToString("HH:mm")
                    }
                );

            return Json(latestData);
        }

        [HttpPost]
        public IActionResult SetAcuMode([FromBody] AcuModeRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.Device))
                {
                    return Json(new { success = false, error = "Invalid request payload." });
                }

                var latestRecord = _context.AcuRelay
                    .Where(x => x.fldDevice == request.Device)
                    .OrderByDescending(x => x.fldCreatedAt)
                    .FirstOrDefault();

                if (latestRecord == null)
                {
                    return Json(new { success = false, error = "No relay record found" });
                }

                latestRecord.fldOn = request.fldOn;

                if (request.fldOn == 0)
                {
                    latestRecord.fldFan = 0;
                    latestRecord.fldCool = 0;
                    latestRecord.fldStatus = "off";
                }
                else
                {
                    latestRecord.fldFan = request.fldFan;
                    latestRecord.fldCool = request.fldCool;
                    latestRecord.fldStatus = request.fldCool == 1 ? "cool" : (request.fldFan == 1 ? "fan" : "on");
                }

                _context.AcuRelay.Update(latestRecord);
                _context.SaveChanges();

                return Json(new { 
                    success = true, 
                    fldOn = latestRecord.fldOn, 
                    fldFan = latestRecord.fldFan, 
                    fldCool = latestRecord.fldCool,
                    fldStatus = latestRecord.fldStatus
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult SaveAcuSchedule([FromBody] AcuScheduleRequest request)
        {
            if (request == null || request.Devices == null || !request.Devices.Any())
            {
                return Json(new { success = false, error = "No devices specified." });
            }

            string[] formats = { 
                "yyyy-MM-ddTHH:mm:ss.fffZ", 
                "yyyy-MM-ddTHH:mm:ssZ",     
                "yyyy-MM-ddTHH:mm",         
                "yyyy-MM-dd HH:mm",         
                "yyyy-MM-ddTHH:mm:ss",  
                "yyyy-MM-dd HH:mm:ss" 
            };

            if (!DateTime.TryParseExact(request.StartTime, formats, 
                                        System.Globalization.CultureInfo.InvariantCulture, 
                                        System.Globalization.DateTimeStyles.None, 
                                        out DateTime parsedStart))
            {
                return Json(new { success = false, error = $"Invalid Start Time format: '{request.StartTime}'" });
            }

            if (!DateTime.TryParseExact(request.EndTime, formats, 
                                        System.Globalization.CultureInfo.InvariantCulture, 
                                        System.Globalization.DateTimeStyles.None, 
                                        out DateTime parsedEnd))
            {
                return Json(new { success = false, error = $"Invalid End Time format: '{request.EndTime}'" });
            }

            // Force both to Local Time if parsed from ISO strings to keep target hours accurate
            if (request.StartTime.EndsWith("Z") || parsedStart.Kind == DateTimeKind.Utc) { parsedStart = parsedStart.ToLocalTime(); }
            if (request.EndTime.EndsWith("Z") || parsedEnd.Kind == DateTimeKind.Utc) { parsedEnd = parsedEnd.ToLocalTime(); }

            // 💡 REMOVED THE BLOCK: "if (parsedStart >= parsedEnd)"
            // This allows your background service routine to interpret StartTime as the execution trigger 
            // to activate the unit, and EndTime as the execution trigger to stop/turn off the device, 
            // even if the hours transition over midnight or reverse order.

            try
            {
                foreach (var deviceName in request.Devices)
                {
                    var trimmedName = deviceName.Trim();
                    
                    var record = _context.ACURegistrations
                                        .FirstOrDefault(x => x.fldAcuDevice == trimmedName);

                    if (record != null)
                    {
                        // Update properties directly inside your SQL Server database context
                        record.fldStartTime = parsedStart;
                        record.fldEndTime = parsedEnd;
                    }
                }

                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = $"Database save error: {ex.Message}" });
            }
        }
[HttpGet]
public IActionResult GetAcuThresholds(string acuDevice)
{
    try
    {
        // 1. Try device-specific first, then fall back to global (fldDevice == null)
        var threshold = _context.ACURanges
            .AsEnumerable()
            .Where(x => x.fldDevice != null &&
                        x.fldDevice.Replace(" ", "").Trim()
                         .Equals(acuDevice.Replace(" ", "").Trim(), StringComparison.OrdinalIgnoreCase))
            .FirstOrDefault()
            ?? _context.ACURanges
                .AsEnumerable()
                .FirstOrDefault(x => x.fldDevice == null);

        // 2. Hard-coded defaults if absolutely nothing is found in the database
        if (threshold == null)
        {
            return Json(new {
                tempMin = 26.0, tempMax = 28.0,
                humMin  = 40.0, humMax  = 80.0,
                
                cmpr1Min = 0.5, cmpr1Max = 30.0,
                cmpr2Min = 0.5, cmpr2Max = 30.0,
                cmpr3Min = 0.5, cmpr3Max = 30.0,
                
                indoorFanMin   = 0.5, indoorFanMax   = 10.0,
                outdoorFan1Min = 0.5, outdoorFan1Max = 10.0,
                outdoorFan2Min = 0.5, outdoorFan2Max = 10.0
            });
        }

        // 3. Return the specific properties mapping directly to your new table schema
        return Json(new {
            tempMin = threshold.fldTempMin,
            tempMax = threshold.fldTempMax,
            humMin  = threshold.fldHumMin,
            humMax  = threshold.fldHumMax,
            
            cmpr1Min = threshold.fldCmpr1Min,
            cmpr1Max = threshold.fldCmpr1Max,
            cmpr2Min = threshold.fldCmpr2Min,
            cmpr2Max = threshold.fldCmpr2Max,
            cmpr3Min = threshold.fldCmpr3Min,
            cmpr3Max = threshold.fldCmpr3Max,
            
            indoorFanMin   = threshold.fldIndoorFanMin,
            indoorFanMax   = threshold.fldIndoorFanMax,
            outdoorFan1Min = threshold.fldOutdoorFan1Min,
            outdoorFan1Max = threshold.fldOutdoorFan1Max,
            outdoorFan2Min = threshold.fldOutdoorFan2Min,
            outdoorFan2Max = threshold.fldOutdoorFan2Max
        });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, error = ex.Message });
    }
}

[HttpPost]
public IActionResult SaveAcuThresholds([FromBody] AcuThresholdRequest request)
{
    try
    {
        if (request == null || string.IsNullOrEmpty(request.AcuDevice))
            return Json(new { success = false, error = "Device is required." });

        var cleanDevice = request.AcuDevice.Trim();

        var existing = _context.ACURanges
            .AsEnumerable()
            .FirstOrDefault(x => x.fldDevice != null &&
                                 x.fldDevice.Trim().Equals(cleanDevice, StringComparison.OrdinalIgnoreCase));

        if (existing != null)
        {
            // Update base metrics
            existing.fldTempMin = request.TempMin;
            existing.fldTempMax = request.TempMax;
            existing.fldHumMin  = request.HumMin;
            existing.fldHumMax  = request.HumMax;
            
            // Update individual compressor metrics
            existing.fldCmpr1Min = request.Cmpr1Min;
            existing.fldCmpr1Max = request.Cmpr1Max;
            existing.fldCmpr2Min = request.Cmpr2Min;
            existing.fldCmpr2Max = request.Cmpr2Max;
            existing.fldCmpr3Min = request.Cmpr3Min;
            existing.fldCmpr3Max = request.Cmpr3Max;
            
            // Update individual fan metrics
            existing.fldIndoorFanMin   = request.IndoorFanMin;
            existing.fldIndoorFanMax   = request.IndoorFanMax;
            existing.fldOutdoorFan1Min = request.OutdoorFan1Min;
            existing.fldOutdoorFan1Max = request.OutdoorFan1Max;
            existing.fldOutdoorFan2Min = request.OutdoorFan2Min;
            existing.fldOutdoorFan2Max = request.OutdoorFan2Max;
            
            existing.fldUpdateAt = DateTime.Now;
            _context.ACURanges.Update(existing);
        }
        else
        {
            // Insert a completely new device profile
            _context.ACURanges.Add(new Acu_ranges {
                fldDevice   = cleanDevice,
                fldTempMin  = request.TempMin,
                fldTempMax  = request.TempMax,
                fldHumMin   = request.HumMin,
                fldHumMax   = request.HumMax,
                
                fldCmpr1Min = request.Cmpr1Min,
                fldCmpr1Max = request.Cmpr1Max,
                fldCmpr2Min = request.Cmpr2Min,
                fldCmpr2Max = request.Cmpr2Max,
                fldCmpr3Min = request.Cmpr3Min,
                fldCmpr3Max = request.Cmpr3Max,
                
                fldIndoorFanMin   = request.IndoorFanMin,
                fldIndoorFanMax   = request.IndoorFanMax,
                fldOutdoorFan1Min = request.OutdoorFan1Min,
                fldOutdoorFan1Max = request.OutdoorFan1Max,
                fldOutdoorFan2Min = request.OutdoorFan2Min,
                fldOutdoorFan2Max = request.OutdoorFan2Max,
                
                fldUpdateAt = DateTime.Now
            });
        }

        _context.SaveChanges();
        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, error = ex.Message });
    }
}

        // Also update SaveRaspiRegistration to use ACURegistrations
        [HttpPost]
        public IActionResult SaveRaspiRegistration([FromBody] RaspiRegistrationRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.AcuDevice))
                    return Json(new { success = false, error = "Device required." });

                var cleanDevice = request.AcuDevice.Replace(" ", "").Trim();

                var existing = _context.ACURegistrations
                    .AsEnumerable()
                    .FirstOrDefault(x => x.fldAcuDevice != null &&
                                         x.fldAcuDevice.Replace(" ", "").Trim()
                                          .Equals(cleanDevice, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    existing.fldRaspiID = request.RaspiIP;
                    _context.ACURegistrations.Update(existing);
                }
                else
                {
                    _context.ACURegistrations.Add(new ACURegistration
                    {
                        fldAcuDevice = request.AcuDevice.Trim(),
                        fldRaspiID = request.RaspiIP
                    });
                }

                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
[HttpGet]
public IActionResult GetDeviceHistory(string device)
{
    try
    {
        if (string.IsNullOrEmpty(device))
            return Json(new List<object>());

        // 1. Clean up incoming frontend device string 
        string cleanIncoming = device.Trim(); // e.g. "PAC2- 1"
        string alternateSpacing = cleanIncoming;

        // Create standard variations to match database format anomalies precisely
        if (cleanIncoming.Contains("-") && !cleanIncoming.Contains("- "))
        {
            alternateSpacing = cleanIncoming.Replace("-", "- "); // "PAC2-1" -> "PAC2- 1"
        }
        else if (cleanIncoming.Contains("- "))
        {
            alternateSpacing = cleanIncoming.Replace("- ", "-"); // "PAC2- 1" -> "PAC2-1"
        }

        // 2. Query data using strict, exact equality constraints on Trimmed strings
        // This stops "PAC2- 1" from pulling "PAC2-11", "PAC2-12", etc.
        var logs = _context.DeviceMessages
            .Where(x => x.fldDevice != null && 
                        (x.fldDevice.Trim() == cleanIncoming || x.fldDevice.Trim() == alternateSpacing))
            .OrderByDescending(x => x.fldCreatedAt)
            .Take(50)
            .Select(x => new
            {
                fldMessage = !string.IsNullOrEmpty(x.fldMessage) ? x.fldMessage : "No Message Logged",
                fldType      = x.fldType ?? "Log",   // ✅ ADD THIS LINE
                fldCreatedAt = x.fldCreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
            })
            .ToList();

        return Json(logs);
    }
    catch (Exception ex)
    {
        return Json(new List<object> { 
            new { fldMessage = $"⚠️ Database Error: {ex.Message}", fldCreatedAt = "--" } 
        });
    }
}

        [HttpPost]
        public IActionResult LogDeviceMessage([FromBody] DeviceMessageRequest request)
        {
            if (string.IsNullOrEmpty(request?.Device)) return BadRequest();
            try
            {
                if (string.IsNullOrEmpty(request?.Device) || string.IsNullOrEmpty(request?.Message))
                    return Json(new { success = false, error = "Device and message required." });

                _context.DeviceMessages.Add(new DeviceMessage {
                    fldDevice    = request.Device.Trim(),
                    fldMessage   = request.Message,
                    fldType      = "Log",
                    fldCreatedAt = DateTime.Now
                });

                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        public class DeviceMessageRequest
        {
            public string? Device  { get; set; }
            public string? Message { get; set; }
        }

        public class AcuScheduleRequest
        {
            public List<string> Devices { get; set; }
            public string StartTime { get; set; } // Kept as string to bypass automatic UTC/ISO parser failures
            public string EndTime { get; set; }
        }

        // ── Request models ──
        public class AcuThresholdRequest
{
    public string AcuDevice { get; set; }
    public decimal TempMin { get; set; }
    public decimal TempMax { get; set; }
    public decimal HumMin { get; set; }
    public decimal HumMax { get; set; }
    
    public decimal Cmpr1Min { get; set; }
    public decimal Cmpr1Max { get; set; }
    public decimal Cmpr2Min { get; set; }
    public decimal Cmpr2Max { get; set; }
    public decimal Cmpr3Min { get; set; }
    public decimal Cmpr3Max { get; set; }
    
    public decimal IndoorFanMin { get; set; }
    public decimal IndoorFanMax { get; set; }
    public decimal OutdoorFan1Min { get; set; }
    public decimal OutdoorFan1Max { get; set; }
    public decimal OutdoorFan2Min { get; set; }
    public decimal OutdoorFan2Max { get; set; }
}


        public class AcuModeRequest
        {
            public string? Device { get; set; }
            public int fldFan { get; set; }
            public int fldCool { get; set; }
            public int fldOn { get; set; } 
        }

        public class RaspiRegistrationRequest
        {
            public string? AcuDevice { get; set; }
            public string? RaspiIP { get; set; }
        }
    }
}