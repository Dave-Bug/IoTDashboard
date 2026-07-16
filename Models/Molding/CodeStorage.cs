using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace IoT_Engineering_Dashboard.Models.Molding

{
    [Table("tbl_code")]
    public class CodeStorage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int fldID { get; set; }

        public string fldTitle { get; set; }

        public string fldCategory { get; set; }

        public string fldLanguage { get; set; }

        public string fldDescription { get; set; }

        public string fldCodeContent { get; set; }

        public DateTime fldUploadedDate { get; set; }

        public string fldUploadedBy { get; set; }
    }
}