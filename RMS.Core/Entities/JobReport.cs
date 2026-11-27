using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Job_Reports")]
    public class JobReport
    {
        public JobReport()
        {
            Status = "PENDING";
            CreatedAt = DateTime.Now;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int JobId { get; set; }

        public int? ReporterUserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string ReporterEmail { get; set; }

        [MaxLength(255)]
        public string ReporterName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Reason { get; set; } // 'FRAUD', 'INACCURATE', 'FEES', 'INAPPROPRIATE', 'EXPIRED', 'OTHER'

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } // 'PENDING', 'RESOLVED', 'DISMISSED'

        [MaxLength(1000)]
        public string AdminNote { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }

        [ForeignKey("ReporterUserId")]
        public virtual User ReporterUser { get; set; }
    }
}
