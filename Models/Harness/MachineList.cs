using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Harness
{
    [Table("EMS_MachineMasterlist")] // exact table name in DB
    public class MachineList
    {
        [Key]
        public long fldID { get; set; }
        public string fldMachineID { get; set; }
        public string fldModel { get; set; }
        public string fldManufacturer { get; set; }
        public string fldMachineNo { get; set; }
        public string fldStatus { get; set; }
        public int fldActive { get; set; }
    }
}
