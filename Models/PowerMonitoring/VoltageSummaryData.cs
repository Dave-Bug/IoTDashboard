using IoT_Engineering_Dashboard.Models.PowerMonitoring.VoltageSummary;

namespace IoT_Engineering_Dashboard.Models.PowerMonitoring
{
    public class VoltageSummaryData
    {
        public List<WeeklyVoltageStatsData> WeeklyStats { get; set; }
        public List<AlertHeaderData> EventLog { get; set; }
    }
}