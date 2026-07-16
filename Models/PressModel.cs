using IoT_Engineering_Dashboard.Models.Press;

namespace IoT_Engineering_Dashboard.Models
{
    public class PressModel
    {
        public PressErrorCounter ErrorCounter { get; set; } = new();
        public List<PressErrorLog> ErrorLogs { get; set; } = new();
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
    }
}
