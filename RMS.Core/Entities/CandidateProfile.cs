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

        public string Skills { get; set; }
        public string Experience { get; set; }
        public string Education { get; set; }
        public bool? IsSeekingJob { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<CV> CVs { get; set; }
        public virtual ICollection<Bookmark> Bookmarks { get; set; }
    }
}
