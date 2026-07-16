using IoT_Engineering_Dashboard.Data;
using Microsoft.AspNetCore.Mvc;

namespace IoT_Engineering_Dashboard.Controllers.OilProof
{
    public class HistogramController : Controller
    {
        private readonly DbContextParameters _db;


        public HistogramController(DbContextParameters db)
        {
            _db = db;

        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("Histogram/Data")]
        public IActionResult ShowHistogram()
        {
            return View("~/Views/OilProof/ShowHistogram.cshtml");
        }

        [HttpPost("Histogram/{field}")]
        public List<object> GenerateHistogram(string field, double ucl = 0, double lcl = 0, double steps = 1)
        {
            List<object> histogramData = new();

            // Define the configuration for each field
            var fieldSettings = new Dictionary<string, (double UCL, double LCL, double Step)>
            {
                // -- Monitoring --
                ["tankTempA"] = (60, 40, 0.3),
                ["tankTempB"] = (50, 30, 0.12),
                ["motionValA"] = (2, 0, 0.1),
                ["motionValB"] = (2, 0, 0.1),
                ["pumpRevA"] = (4200, 0, 200),
                ["pumpRevB"] = (4200, 0, 200),
                ["returnValA"] = (10, 0, 0.5),
                ["returnValB"] = (10, 0, 0.5),
                ["pumpPresA"] = (2, 0, 0.1),
                ["pumpPresB"] = (1.5, 0, 0.1),
                ["mixRise"] = (15, 0, 0.5),

                // -- Details of Temp. --
                ["tankLiqA"] = (60, 40, 0.3),
                ["tankLiqB"] = (50, 30, 0.13),
                ["hoseTempA"] = (60, 40, 0.2),
                ["hoseTempB"] = (50, 30, 0.2),
                ["tankRoomA"] = (60, 40, 0.8),
                ["tankRoomB"] = (50, 30, 0.7),
                ["mixingHead"] = (55, 35, 0.9)
            };

            // Overwrite incoming ucl, lcl, steps if field matches
            if (fieldSettings.TryGetValue(field, out var setting))
            {
                (ucl, lcl, steps) = setting;
            }

            double lowerLimit = lcl;
            double upperLimit = ucl;

            // Fetch latest 3600 records
            var latestRecords = _db.RPI_OilProofMonitoring
                .OrderByDescending(x => x.fldId)
                .Take(3600)
                .AsEnumerable();

            // Generate all possible ranges
            var allRanges = new List<(double Lower, double Upper)>();
            for (double current = lowerLimit; current < upperLimit; current += steps)
            {
                allRanges.Add((current, current + steps));
            }

            List<int> frequencies = new(new int[allRanges.Count]);

            // Map the field to the actual database column
            foreach (var record in latestRecords)
            {
                double value = field switch
                {
                    // -- Monitoring --
                    "tankTempA" => record.fldTankTempA,
                    "tankTempB" => record.fldTankTempB,
                    "motionValA" => record.fldMotionValA,
                    "motionValB" => record.fldMotionValB,
                    "pumpRevA" => record.fldPumpRevolutionA,
                    "pumpRevB" => record.fldPumpRevolutionB,
                    "returnValA" => record.fldReturnValA,
                    "returnValB" => record.fldReturnValB,
                    "pumpPresA" => record.fldPumpPresA,
                    "pumpPresB" => record.fldPumpPresB,
                    "mixRise" => record.fldMixRise,

                    // -- Details of Temp. --
                    "tankLiqA" => record.fldTankLiquidA,
                    "tankLiqB" => record.fldTankLiquidB,
                    "hoseTempA" => record.fldHoseTempA,
                    "hoseTempB" => record.fldHoseTempB,
                    "tankRoomA" => record.fldTankRoomA,
                    "tankRoomB" => record.fldTankRoomB,
                    "mixingHead" => record.fldMixingHead,

                    _ => double.NaN
                };

                //if (double.IsNaN(value)) continue; // Skip if no matching field
                if (double.IsNaN(value) || value == 0) continue;

                // Count into ranges
                for (int i = 0; i < allRanges.Count; i++)
                {
                    if (value >= allRanges[i].Lower && value < allRanges[i].Upper)
                    {
                        frequencies[i]++;
                        break;
                    }
                }
            }

            // Generate labels
            var rangeLabels = allRanges
                .Select(r => $"{r.Lower:0.0}-{r.Upper:0.0}")
                .ToList();

            histogramData.Add(rangeLabels);
            histogramData.Add(frequencies);

            return histogramData;
        }
    }
}
