using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.PowerMonitoring.VoltageSummary
{
    [Table("tblAlertHeader", Schema = "dbo")]   // <-- tells EF the real table name
    public class AlertHeaderData
    {
        [Key]                                   // <-- primary key
        public int fldid { get; set; }

        public string fldTitle { get; set; }
        public string fldSubject { get; set; }
        public DateTime fldTimestamp { get; set; }
    }
}