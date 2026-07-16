namespace IoT_Engineering_Dashboard.Models.PowerMonitoring.VoltageSummary
{
    public class WeeklyVoltageStatsData
    {
        public int Year { get; set; }
        public int Week { get; set; }
        public double MinVoltageA { get; set; }
        public double AvgVoltageA { get; set; }
        public double MaxVoltageA { get; set; }
        public double MinVoltageB { get; set; }
        public double AvgVoltageB { get; set; }
        public double MaxVoltageB { get; set; }
        public double MinVoltageC { get; set; }
        public double AvgVoltageC { get; set; }
        public double MaxVoltageC { get; set; }
    }
}