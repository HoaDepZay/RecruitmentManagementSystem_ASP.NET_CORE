using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Applications")]
    public class Application
    {
        [Key]
        [StringLength(128)]
        public string ApplicationId { get; set; }

        [Required]
        [StringLength(128)]
        public string JobId { get; set; }

        [Required]
        [StringLength(128)]
        public string CvId { get; set; }

        public string CoverLetter { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; }
        
        public string EmployerNote { get; set; }
        
        public DateTime? AppliedAt { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("CvId")]
        public virtual CV CV { get; set; }
    }
}
