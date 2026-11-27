using System.Data.Entity;
using RMS.Core.Entities;

namespace RMS.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(string connectionString) : base(connectionString)
        {
            Database.SetInitializer<AppDbContext>(null);
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Level> Levels { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserOtp> UserOtps { get; set; }
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyMember> CompanyMembers { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<CandidateCv> CandidateCvs { get; set; }
        public DbSet<CandidateSkill> CandidateSkills { get; set; }
        public DbSet<CandidateExperience> CandidateExperiences { get; set; }
        public DbSet<CandidateEducation> CandidateEducations { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobCategory> JobCategories { get; set; }
        public DbSet<JobLocation> JobLocations { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<ApplicationHistory> ApplicationHistories { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<JobReport> JobReports { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Composite Keys
            modelBuilder.Entity<CompanyMember>()
                .HasKey(cm => new { cm.CompanyId, cm.UserId });

            modelBuilder.Entity<JobCategory>()
                .HasKey(jc => new { jc.JobId, jc.CategoryId });

            modelBuilder.Entity<JobLocation>()
                .HasKey(jl => new { jl.JobId, jl.LocationId });

            modelBuilder.Entity<SavedJob>()
                .HasKey(sj => new { sj.CandidateId, sj.JobId });

            // Relationships to prevent circular cascade delete
            modelBuilder.Entity<CompanyMember>()
                .HasRequired(cm => cm.Company)
                .WithMany(c => c.CompanyMembers)
                .HasForeignKey(cm => cm.CompanyId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CompanyMember>()
                .HasRequired(cm => cm.User)
                .WithMany(u => u.CompanyMembers)
                .HasForeignKey(cm => cm.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Candidate>()
                .HasRequired(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobCategory>()
                .HasRequired(jc => jc.Job)
                .WithMany(j => j.JobCategories)
                .HasForeignKey(jc => jc.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobCategory>()
                .HasRequired(jc => jc.Category)
                .WithMany(c => c.JobCategories)
                .HasForeignKey(jc => jc.CategoryId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobLocation>()
                .HasRequired(jl => jl.Job)
                .WithMany(j => j.JobLocations)
                .HasForeignKey(jl => jl.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<JobLocation>()
                .HasRequired(jl => jl.Location)
                .WithMany(l => l.JobLocations)
                .HasForeignKey(jl => jl.LocationId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SavedJob>()
                .HasRequired(sj => sj.Candidate)
                .WithMany(c => c.SavedJobs)
                .HasForeignKey(sj => sj.CandidateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<SavedJob>()
                .HasRequired(sj => sj.Job)
                .WithMany(j => j.SavedJobs)
                .HasForeignKey(sj => sj.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Application>()
                .HasRequired(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Application>()
                .HasRequired(a => a.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Application>()
                .HasRequired(a => a.CandidateCv)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CvId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ApplicationHistory>()
                .HasRequired(ah => ah.Application)
                .WithMany(a => a.ApplicationHistories)
                .HasForeignKey(ah => ah.ApplicationId)
                .WillCascadeOnDelete(false);
        }
    }
}
