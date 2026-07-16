using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.OilProof
{
    public class ControlLimit
    {
        [Key]
        public int fldId { get; set; }

        public string fldMachineId { get; set; }

        public double fldTankTemp_upA { get; set; }

        public double fldTankTemp_lowA { get; set; }

        public double fldTankTemp_upB { get; set; }

        public double fldTankTemp_lowB { get; set; }

        public int fldPumpRevolution_upA { get; set; }

        public int fldPumpRevolution_lowA { get; set; }

        public int fldPumpRevolution_upB { get; set; }

        public int fldPumpRevolution_lowB { get; set; }

        public double fldPumpPres_upA { get; set; }

        public double fldPumpPres_lowA { get; set; }

        public double fldPumpPres_upB { get; set; }

        public double fldPumpPres_lowB { get; set; }

        public double fldMotionVal_upA { get; set; }

        public double fldMotionVal_lowA { get; set; }

        public double fldMotionVal_upB { get; set; }

        public double fldMotionVal_lowB { get; set; }

        public double fldReturnVal_upA { get; set; }

        public double fldReturnVal_lowA { get; set; }

        public double fldReturnVal_upB { get; set; }

        public double fldReturnVal_lowB { get; set; }

        public double fldMixRise_up { get; set; }

        public double fldMixRise_low { get; set; }

        public double fldTankLiquid_upA { get; set; }

        public double fldTankLiquid_lowA { get; set; }

        public double fldTankLiquid_upB { get; set; }

        public double fldTankLiquid_lowB { get; set; }

        public double fldTankRoom_upA { get; set; }

        public double fldTankRoom_lowA { get; set; }

        public double fldTankRoom_upB { get; set; }

        public double fldTankRoom_lowB { get; set; }

        public double fldHoseTemp_upA { get; set; }

        public double fldHoseTemp_lowA { get; set; }

        public double fldHoseTemp_upB { get; set; }

        public double fldHoseTemp_lowB { get; set; }

        public double fldMixingHead_up { get; set; }

        public double fldMixingHead_low { get; set; }

    }
}
