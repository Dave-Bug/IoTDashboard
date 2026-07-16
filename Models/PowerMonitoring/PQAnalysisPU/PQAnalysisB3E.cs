
using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.PowerMonitoring.PQAnalysisPU
{
    public class PQAnalysisB3E
    {
        [Key]
        public int fldId { get; set; }

        public string fldGeneratedId { get; set; }
        public double fldCurrentA { get; set; }
        public double fldCurrentB { get; set; }
        public double fldCurrentC { get; set; }

        public double fldVoltageA { get; set; }
        public double fldVoltageB { get; set; }
        public double fldVoltageC { get; set; }

        public double fldActivePower { get; set; }
        public double fldTotalEnergyConsumption { get; set; }

        public DateTime fldDateRegistered { get; set; }
    }
}
