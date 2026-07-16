using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Molding
{
    [Table("tbl_tempzones")]
        public class Tempzones
        {
            [Key]
            public int fldId { get; set; }
            public string fldNozzle { get; set; }
            public string fldFront { get; set; }
            public string fldMiddle { get; set; }
            public string fldRear1 { get; set; }
            public string fldRear2 { get; set; }
            public string fldFeed { get; set; }
            public string? fldMachineID { get; set; }
        }
}
