using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.Circuit
{
    public class CircuitErrorLog
    {
        [Key]
        public int? fldId { get; set; }
        public string? fldControlNo { get; set; }
        public string? fldDeviceNo { get; set; }
        public DateTime? fldDowntime { get; set; }
        public DateTime? fldUptime { get; set; }
    }
}
