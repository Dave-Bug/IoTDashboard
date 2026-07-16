using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Temperature

{
    [Table("tbl_acus_relay")]
    public class ACU_Relay
    {
        [Key]
        public int? fldID { get; set; }
        public DateTime fldCreatedAt { get; set; }
        public string? fldDevice { get; set; }
        public int? fldCool {get; set;}
        public int? fldFan { get; set; }

         public string? fldStatus { get; set; }
          public int? fldOn { get; set; }
    }
}
