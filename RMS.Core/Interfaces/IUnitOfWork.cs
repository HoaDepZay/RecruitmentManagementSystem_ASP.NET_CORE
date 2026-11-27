using System;
using RMS.Core.Entities;

namespace RMS.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Repositories hiện có
        IGenericRepository<User> Users { get; }
        IGenericRepository<UserOtp> UserOtps { get; }
        IGenericRepository<UserRefreshToken> UserRefreshTokens { get; }
        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Location> Locations { get; }
        IGenericRepository<Level> Levels { get; }
        IGenericRepository<Company> Companies { get; }
        IGenericRepository<CompanyMember> CompanyMembers { get; }
        IGenericRepository<Candidate> Candidates { get; }
        IGenericRepository<CandidateCv> CandidateCvs { get; }
        IGenericRepository<CandidateSkill> CandidateSkills { get; }
        IGenericRepository<CandidateExperience> CandidateExperiences { get; }
        IGenericRepository<CandidateEducation> CandidateEducations { get; }
        IGenericRepository<Job> Jobs { get; }
        IGenericRepository<JobCategory> JobCategories { get; }
        IGenericRepository<JobLocation> JobLocations { get; }
        IGenericRepository<SavedJob> SavedJobs { get; }
        IGenericRepository<Application> Applications { get; }
        IGenericRepository<ApplicationHistory> ApplicationHistories { get; }
        IGenericRepository<Notification> Notifications { get; }
        IGenericRepository<JobReport> JobReports { get; }

        // Repositories Candidate-Centric mới
        IGenericRepository<CandidateJobAlert> CandidateJobAlerts { get; }
        IGenericRepository<CompanyReview> CompanyReviews { get; }
        IGenericRepository<CandidateFollowedCompany> CandidateFollowedCompanies { get; }
        IGenericRepository<CandidateCareerExpectation> CandidateCareerExpectations { get; }

        int Complete();
    }
}
