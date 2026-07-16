using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Temperature
{
    [Table("tbl_acu_range_registration")]
    public class Acu_ranges
    {
        [Key]
        public int fldID { get; set; } 
        
        public string? fldDevice { get; set; }
        
        public decimal? fldTempMin { get; set; }
        public decimal? fldTempMax { get; set; }
        public decimal? fldHumMin { get; set; }
        public decimal? fldHumMax { get; set; }
        
        // --- NEW INDIVIDUAL COMPRESSOR PROPERTIES ---
        public decimal? fldCmpr1Min { get; set; }
        public decimal? fldCmpr1Max { get; set; }
        public decimal? fldCmpr2Min { get; set; }
        public decimal? fldCmpr2Max { get; set; }
        public decimal? fldCmpr3Min { get; set; }
        public decimal? fldCmpr3Max { get; set; }

        // --- NEW INDIVIDUAL FAN PROPERTIES ---
        public decimal? fldIndoorFanMin { get; set; }
        public decimal? fldIndoorFanMax { get; set; }
        public decimal? fldOutdoorFan1Min { get; set; }
        public decimal? fldOutdoorFan1Max { get; set; }
        public decimal? fldOutdoorFan2Min { get; set; }
        public decimal? fldOutdoorFan2Max { get; set; }

        public DateTime fldUpdateAt { get; set; }
    }
}