using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Companies")]
    public class Company
    {
        [Key]
        [StringLength(128)]
        public string CompanyId { get; set; }

        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [StringLength(100)]
        public string TaxCode { get; set; }

        public string Address { get; set; }
        
        [StringLength(255)]
        public string Website { get; set; }
        
        public string LogoUrl { get; set; }
        public string LicenseUrl { get; set; }
        
        [StringLength(50)]
        public string ApprovalStatus { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<Job> Jobs { get; set; }
    }
}
