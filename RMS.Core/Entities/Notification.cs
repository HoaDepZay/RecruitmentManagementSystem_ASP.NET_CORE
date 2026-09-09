using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Notifications")]
    public class Notification
    {
        [Key]
        [StringLength(128)]
        public string NotificationId { get; set; }

        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [StringLength(50)]
        public string Type { get; set; }

        public string Content { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
