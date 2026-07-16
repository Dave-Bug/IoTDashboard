using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Temperature
{
    [Table("tbl_acuregistration")]
    public class ACURegistration
    {
        [Key]
        public int? fldID { get; set; }
        
        public string? fldRaspiID { get; set; }
        
        public string? fldAcuDevice { get; set; }

        // ✅ New fields matching your database updates
        public DateTime? fldStartTime { get; set; }
        
        public DateTime? fldEndTime { get; set; }
    }
}