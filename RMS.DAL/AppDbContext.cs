using System.Data.Entity;
using RMS.Core.Entities;

namespace RMS.DAL
{
    public class AppDbContext : DbContext
    {
        // Truyền chuỗi kết nối từ Web.config (hoặc connections.config) có tên "DefaultConnection"
        public AppDbContext() : base("name=DefaultConnection")
        {
            // Không tự động tạo DB vì chúng ta đã tạo Database từ trước bằng SQL script
            Database.SetInitializer<AppDbContext>(null);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<CandidateProfile> CandidateProfiles { get; set; }
        public DbSet<CV> CVs { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Industry> Industries { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Bookmark> Bookmarks { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fluent API (nếu cần thiết để ghi đè Data Annotations)
            // Ví dụ: Bỏ cascading delete để tránh lỗi vòng lặp foreign key
            modelBuilder.Entity<Application>()
                .HasRequired(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Application>()
                .HasRequired(a => a.CV)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CvId)
                .WillCascadeOnDelete(false);
                
            modelBuilder.Entity<Bookmark>()
                .HasRequired(b => b.Job)
                .WithMany(j => j.Bookmarks)
                .HasForeignKey(b => b.JobId)
                .WillCascadeOnDelete(false);
        }
    }
}
