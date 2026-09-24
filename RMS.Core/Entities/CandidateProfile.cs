using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("CandidateProfiles")]
    public class CandidateProfile
    {
        [Key]
        [StringLength(128)]
        public string ProfileId { get; set; }

        [Required]
        [StringLength(128)]
        public string UserId { get; set; }

        [Required]
        [StringLength(255)]
        public string FullName { get; set; }

        public string Address { get; set; }
        
        [StringLength(20)]
        public string Phone { get; set; }
        
        [StringLength(255)]
        public string ContactEmail { get; set; }
        
        public string GithubUrl { get; set; }
        public string LinkedInUrl { get; set; }
        
        public string Summary { get; set; }
        
        [StringLength(128)]
        public string IndustryId { get; set; }

        public string Skills { get; set; }
        public string TechStacks { get; set; } // TopDev style tech mapping
        public string Experience { get; set; }
        public string Education { get; set; }
        public string Languages { get; set; }
        public string Projects { get; set; }
        public string Hobbies { get; set; }
        public string Certificates { get; set; }
        public string AdditionalInfo { get; set; }
        
        [StringLength(50)]
        public string JobSearchStatus { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("IndustryId")]
        public virtual Industry Industry { get; set; }

        public virtual ICollection<CV> CVs { get; set; }
        public virtual ICollection<Bookmark> Bookmarks { get; set; }
    }
}
