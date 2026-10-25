using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RMS.Core.Entities
{
    [Table("Candidates")]
    public class Candidate
    {
        public Candidate()
        {
            JobSearchStatus = true;
            IsDeleted = false;
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
            CandidateCvs = new HashSet<CandidateCv>();
            CandidateSkills = new HashSet<CandidateSkill>();
            CandidateExperiences = new HashSet<CandidateExperience>();
            CandidateEducations = new HashSet<CandidateEducation>();
            SavedJobs = new HashSet<SavedJob>();
            Applications = new HashSet<Application>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        public bool JobSearchStatus { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public virtual ICollection<CandidateCv> CandidateCvs { get; set; }
        public virtual ICollection<CandidateSkill> CandidateSkills { get; set; }
        public virtual ICollection<CandidateExperience> CandidateExperiences { get; set; }
        public virtual ICollection<CandidateEducation> CandidateEducations { get; set; }
        public virtual ICollection<SavedJob> SavedJobs { get; set; }
        public virtual ICollection<Application> Applications { get; set; }
    }
}
