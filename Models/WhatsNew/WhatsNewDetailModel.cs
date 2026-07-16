using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.WhatsNew
{
    [Table("WhatsNewDetails")]
    public class WhatsNewDetailModel
    {
        [Key]
        public int fldId { get; set; }

        public int fldWhatsNewId { get; set; }

        public string fldDetail { get; set; }

        [ForeignKey("fldWhatsNewId")]
        public WhatsNewModel WhatsNew { get; set; }
    }
}