using System;
using RMS.Core.Entities;

namespace RMS.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<User> Users { get; }
        IGenericRepository<CandidateProfile> CandidateProfiles { get; }
        IGenericRepository<CV> CVs { get; }
        IGenericRepository<Company> Companies { get; }
        IGenericRepository<Industry> Industries { get; }
        IGenericRepository<Province> Provinces { get; }
        IGenericRepository<Job> Jobs { get; }
        IGenericRepository<Application> Applications { get; }
        IGenericRepository<Bookmark> Bookmarks { get; }
        IGenericRepository<Notification> Notifications { get; }

        int Complete(); // Trả về số record bị ảnh hưởng sau khi SaveChanges()
    }
}
