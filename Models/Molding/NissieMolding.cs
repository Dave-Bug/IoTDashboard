using System.ComponentModel.DataAnnotations;
namespace IoT_Engineering_Dashboard.Models.Molding
{
    public class NissieMolding
    {
        [Key]
            public int fldId { get; set; }
            public string fldDate { get; set; }
            public string fldTime { get; set; }
            public string fldShots { get; set; }
            public string fldFillTime { get; set; }
            public string fldInjLapTMPos { get; set; }
            public string fldInjectReady { get; set; }
            public string fldVPChgover { get; set; }
            public string fldSRWMostFWD { get; set; }
            public string fldInjEndPos { get; set; }
            public string fldVPChgP { get; set; }
            public string fldSRWMostFWDP { get; set; }
            public string fldInjPeakP { get; set; }
            public string fldInjLapPPos { get; set; }
            public string fldSectionAvgP { get; set; }
            public string fldInjStartP { get; set; }
            public string fldInjStroke { get; set; }
            public string fldInjPLapPos { get; set; }
            public string fldPLastTm { get; set; }
            public string fldMtgReady { get; set; }
            public string fldSrwRotCount { get; set; }
            public string fldMtgTrq { get; set; }
            public string fldMtgDecVSt { get; set; }
            public string fldMtgStop { get; set; }
            public string fldPrePackDstnc { get; set; }
            public string fldPrePackAngle { get; set; }
            public string fldCycleTM { get; set; }
            public string fldNozzle { get; set; }
            public string fldFront { get; set; }
            public string fldMiddle { get; set; }
            public string fldRear1 { get; set; }
            public string fldRear2 { get; set; }
            public string fldFeed { get; set; }
            public string fldLot { get; set; }
            public string fldCaseProdResult { get; set; }
            public string fldRejectCode { get; set; }
            public string fldMoldCode { get; set; }
            public string fldMoldDataName { get; set; }
            public string? fldMachineID { get; set; }
    }
}
