using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IoT_Engineering_Dashboard.Models.Temperature
{
    [Table("tbl_message")]
    public class DeviceMessage
    {
        [Key]
        public int? fldID { get; set; }
        public DateTime fldCreatedAt { get; set; }
        public string? fldType { get; set; }
        public string? fldDevice { get; set; }
         public string? fldMessage { get; set; }
    }
}