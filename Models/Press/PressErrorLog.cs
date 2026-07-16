using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.Press
{
    public class PressErrorLog
    {
        [Key]
        public int? fld_Id { get; set; }
        public string? fld_MCid { get; set; }
        public string? fld_MCname { get; set; }
        public string? fld_ip { get; set; }
        public string? fld_start { get; set; }
        public string? fld_end { get; set; }
        public string? fld_duration { get; set; }
        public string? fld_status { get; set; }
        public string fld_error { get; set; }


        // Convert to Datetime 
        public DateTime? StartTime =>
        DateTime.TryParse(fld_start, out var dt) ? dt : null;

        public DateTime? EndTime =>
            DateTime.TryParse(fld_end, out var dt) ? dt : null;


    }
}
