namespace IoT_Engineering_Dashboard.Models.OilProof
{
    public class OPMachineList
    {
        public int fldID { get; set; }

        public string fldMachineID { get; set; }
        public string fldMachineNo { get; set; }
        public string fldStatus { get; set; }

        public int TotalMachines { get; set; }
        public int ForRepairCount { get; set; }
        public int MonitoringCount { get; set; }
        public int DownCount { get; set; }
    }
}
