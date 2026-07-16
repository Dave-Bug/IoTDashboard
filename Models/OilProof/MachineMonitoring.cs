using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.OilProof
{
    public class MachineMonitoring
    {
        [Key]
        public int fldId { get; set; }
        public string fldMachineId { get; set; } // 0
        public double fldTankTempA { get; set; } // 1
        public double fldTankTempB { get; set; } // 2
        public int fldPumpRevolutionA { get; set; } // 3
        public int fldPumpRevolutionB { get; set; } // 4
        public double fldPumpPresA { get; set; } // 5
        public double fldPumpPresB { get; set; } // 6
        public double fldMotionValA { get; set; } // 7
        public double fldMotionValB { get; set; } // 8
        public double fldReturnValA { get; set; } // 9
        public double fldReturnValB { get; set; } // 10
        public int fldMixRise { get; set; } // 11
        public double fldTankLiquidA { get; set; } // 12
        public double fldTankLiquidB { get; set; } // 13
        public double fldTankRoomA { get; set; } // 14
        public double fldTankRoomB { get; set; } // 15
        public double fldHoseTempA { get; set; } // 16
        public double fldHoseTempB { get; set; } // 17
        public double fldMixingHead { get; set; } // 18
    }
}
