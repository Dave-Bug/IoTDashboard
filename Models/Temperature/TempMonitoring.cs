using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Temperature
{
    [Table("tbl_temperature")]
    public class TempMonitoring
    {
        [Key]
        public int? fldID { get; set; }
        
        // Changed from string? to decimal? to match the optimized database columns
        public decimal? fldTemperature { get; set; }
        public decimal? fldHumidity { get; set; }
        
        public DateTime fldCreatedAt { get; set; }
        public string? fldStatus { get; set; }
        public string? fldDevice { get; set; }
    }
}