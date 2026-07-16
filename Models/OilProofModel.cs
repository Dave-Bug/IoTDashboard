using IoT_Engineering_Dashboard.Models.OilProof;

namespace IoT_Engineering_Dashboard.Models
{
    public class OilProofModel
    {
        public OPMachineCounter MachineCounter { get; set; }
        public List<OPMachineList> MachineList { get; set; }
        public string FilterStatus { get; set; }
        public string SortOrder { get; set; }
    }
}
