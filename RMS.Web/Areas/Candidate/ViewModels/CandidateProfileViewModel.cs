using System.Collections.Generic;
using RMS.Core.Entities;

namespace RMS.Web.Areas.Candidate.ViewModels
{
    public class CandidateProfileViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public bool JobSearchStatus { get; set; }

        // Extracted / Related data
        public List<CandidateCv> Cvs { get; set; } = new List<CandidateCv>();
        public List<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();
        public List<CandidateExperience> Experiences { get; set; } = new List<CandidateExperience>();
        public List<CandidateEducation> Educations { get; set; } = new List<CandidateEducation>();
        
        // Helper form fields
        public string SkillsString { get; set; }
        public string Summary { get; set; }
    }
}
