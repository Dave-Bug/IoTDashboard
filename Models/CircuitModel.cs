using IoT_Engineering_Dashboard.Models.Circuit;

namespace IoT_Engineering_Dashboard.Models
{
    public class CircuitModel
    {
        public CircuitErrorCounter ErrorCounter { get; set; } = new();
        public List<CircuitErrorLog> ErrorLogs { get; set; } = new();
        public List<CircuitCurrentRunning> CurrentRunning {  get; set; } = new();
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }
}
