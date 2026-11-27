using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Companies")]
    public class Company
    {
        public Company()
        {
            Status = "PENDING";
            IsDeleted = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            CompanyMembers = new HashSet<CompanyMember>();
            Jobs = new HashSet<Job>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        public string CompanyName { get; set; }

        [Required]
        [MaxLength(50)]
        public string TaxCode { get; set; }

        [Required]
        [MaxLength(500)]
        public string Address { get; set; }

        [MaxLength(255)]
        public string Website { get; set; }

        [MaxLength(50)]
        public string Phone { get; set; }

        [MaxLength(255)]
        public string ContactName { get; set; }

        [MaxLength(1000)]
        public string RejectionReason { get; set; }

        [MaxLength(500)]
        public string LogoUrl { get; set; }

        [Required]
        [MaxLength(500)]
        public string BusinessLicenseUrl { get; set; }

        [MaxLength(20)]
        public string Status { get; set; } // 'PENDING', 'APPROVED', 'REJECTED', 'BLOCKED'

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public virtual ICollection<CompanyMember> CompanyMembers { get; set; }
        public virtual ICollection<Job> Jobs { get; set; }
    }
}
