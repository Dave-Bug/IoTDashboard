namespace IoT_Engineering_Dashboard.Models.Harness
{
    public class HarnessModel
    {
        public IEnumerable<HarnessMachine> Machines { get; set; } = new List<HarnessMachine>();
        public IEnumerable<HarnessMachine> MachineLists { get; set; } = new List<HarnessMachine>();
    }

    public class HarnessMachine
    {
        public string fldMachineID { get; set; }
        public string fldModel { get; set; }
        public string fldApplicator { get; set; }
        public string fldShopOrder { get; set; }
        public string fldStatus { get; set; }
        public bool fldActive { get; set; }
        public int fldQuantity { get; set; }
        public int fldCount { get; set; }
    }
}
