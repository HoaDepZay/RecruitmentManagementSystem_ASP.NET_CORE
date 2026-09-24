using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Jobs")]
    public class Job
    {
        [Key]
        [StringLength(128)]
        public string JobId { get; set; }

        [Required]
        [StringLength(128)]
        public string CompanyId { get; set; }

        [Required]
        [StringLength(128)]
        public string IndustryId { get; set; }

        [Required]
        [StringLength(128)]
        public string ProvinceId { get; set; }

        [Required]
        [StringLength(255)]
        public string Title { get; set; }

        public int? SalaryMin { get; set; }
        public int? SalaryMax { get; set; }
        
        [StringLength(100)]
        public string WorkType { get; set; }
        
        public int? Quantity { get; set; }
        
        [Column(TypeName = "date")]
        public DateTime? Deadline { get; set; }
        
        [StringLength(50)]
        public string Status { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        [ForeignKey("IndustryId")]
        public virtual Industry Industry { get; set; }

        [ForeignKey("ProvinceId")]
        public virtual Province Province { get; set; }

        public virtual ICollection<Application> Applications { get; set; }
        public virtual ICollection<Bookmark> Bookmarks { get; set; }
    }
}

