using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.Harness
{
    [Table("IoT_ActualCountings")]
    public class Machine
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int fldId { get; set; }
        public int? fldCount { get; set; }

        public int? fldCuttingBlade { get; set; }

        public string? fldBladeType { get; set; }
        public string? fldApplicator { get; set; }
        public string? fldConductor { get; set; }
        public string? fldInsulator { get; set; }
        public string? fldAnvil { get; set; }
        public int? fldFrequency { get; set; }
        public string? fldPIC { get; set; }
        public string? fldShopOrder { get; set; }

        public int? fldQuantity { get; set; }

        public string? fldRemarks { get; set; }

        public string? fldMachineID { get; set; }

        public DateTime? fldCreatedAt { get; set; } = DateTime.Now;
    }
}
