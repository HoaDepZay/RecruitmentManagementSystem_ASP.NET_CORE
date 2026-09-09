using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Bookmarks")]
    public class Bookmark
    {
        [Key]
        [StringLength(128)]
        public string BookmarkId { get; set; }

        [Required]
        [StringLength(128)]
        public string ProfileId { get; set; }

        [Required]
        [StringLength(128)]
        public string JobId { get; set; }

        public DateTime? SavedAt { get; set; }

        [ForeignKey("ProfileId")]
        public virtual CandidateProfile CandidateProfile { get; set; }

        [ForeignKey("JobId")]
        public virtual Job Job { get; set; }
    }
}
