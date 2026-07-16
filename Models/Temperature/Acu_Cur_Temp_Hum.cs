using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Temperature
{
    [Table("tbl_acu_ct_temp")]
    public class Acu_Cur_Temp_Hum
    {
        [Key]
        public int fldID { get; set; } // Changed from int? to int

        public string? fldCompressor1 { get; set; }
        public string? fldCompressor2 { get; set; }
        public string? fldCompressor3 { get; set; }
        public string? fldIndoorFan { get; set; }
        public string? fldOutdoorFan1 { get; set; }
        public string? fldOutdoorFan2 { get; set; }
        public string? fldDevice { get; set; }
        public DateTime fldCreatedAt { get; set; }

        // Changed from string? to decimal to align with decimal(5,2) database constraints
        public decimal? fldTemperature { get; set; } 
        public decimal? fldHumidity { get; set; }

        public string? fldTempHumStatus { get; set; }
        public string? fldCTStatus { get; set; }
    }
}