using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.Circuit
{
    public class CircuitCurrentRunning
    {
        [Key]
        public int fldId { get; set; }
        public string fldItemNo { get; set; }
        public string fldAcquisitions { get; set; }
        public string fldLaserPRGName { get; set; }
        public string fldLaserPRGNo { get; set; }
        public string fldCameraPRGName { get; set; }
        public string fldStatus { get; set; }
        public int fldCycleTime { get; set; }
    }
}
