using System;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.DAL.Repositories;

namespace RMS.DAL.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IGenericRepository<User> Users { get; private set; }
        public IGenericRepository<CandidateProfile> CandidateProfiles { get; private set; }
        public IGenericRepository<CV> CVs { get; private set; }
        public IGenericRepository<Company> Companies { get; private set; }
        public IGenericRepository<Industry> Industries { get; private set; }
        public IGenericRepository<Province> Provinces { get; private set; }
        public IGenericRepository<Job> Jobs { get; private set; }
        public IGenericRepository<Application> Applications { get; private set; }
        public IGenericRepository<Bookmark> Bookmarks { get; private set; }
        public IGenericRepository<Notification> Notifications { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            // Khởi tạo các Repository cụ thể
            Users = new GenericRepository<User>(_context);
            CandidateProfiles = new GenericRepository<CandidateProfile>(_context);
            CVs = new GenericRepository<CV>(_context);
            Companies = new GenericRepository<Company>(_context);
            Industries = new GenericRepository<Industry>(_context);
            Provinces = new GenericRepository<Province>(_context);
            Jobs = new GenericRepository<Job>(_context);
            Applications = new GenericRepository<Application>(_context);
            Bookmarks = new GenericRepository<Bookmark>(_context);
            Notifications = new GenericRepository<Notification>(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
