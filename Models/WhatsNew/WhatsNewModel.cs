using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.WhatsNew
{
    [Table("WhatsNew")]
    public class WhatsNewModel
    {
        [Key]
        public int fldId { get; set; }

        public string fldVersion { get; set; }

        public string fldTag { get; set; }

        public string fldTitle { get; set; }

        public string fldDescription { get; set; }

        public DateTime fldDate { get; set; }

        public List<WhatsNewDetailModel> Details { get; set; }
    }
}