using System.Data.Entity;
using RMS.Core.Entities;

namespace RMS.DAL
{
    public class AppDbContext : DbContext
    {
        // Truyá»n chuá»—i káº¿t ná»‘i tá»« Web.config (hoáº·c connections.config) cÃ³ tÃªn "DefaultConnection"
        public AppDbContext(string connectionString) : base(connectionString)
        {
            // KhÃ´ng tá»± Ä‘á»™ng táº¡o DB vÃ¬ chÃºng ta Ä‘Ã£ táº¡o Database tá»« trÆ°á»›c báº±ng SQL script
            Database.SetInitializer(new CreateDatabaseIfNotExists<AppDbContext>());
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

            // Fluent API (náº¿u cáº§n thiáº¿t Ä‘á»ƒ ghi Ä‘Ã¨ Data Annotations)
            // VÃ­ dá»¥: Bá» cascading delete Ä‘á»ƒ trÃ¡nh lá»—i vÃ²ng láº·p foreign key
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



