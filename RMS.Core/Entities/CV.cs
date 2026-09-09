using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("CVs")]
    public class CV
    {
        [Key]
        [StringLength(128)]
        public string CvId { get; set; }

        [Required]
        [StringLength(128)]
        public string ProfileId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; }

        [Required]
        public string FileUrl { get; set; }

        public int? FileSizeKb { get; set; }
        public DateTime? UploadedAt { get; set; }

        [ForeignKey("ProfileId")]
        public virtual CandidateProfile CandidateProfile { get; set; }

        public virtual ICollection<Application> Applications { get; set; }
    }
}
