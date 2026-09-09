using System;
using System.Linq;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class JobExpireScheduler
    {
        private readonly IUnitOfWork _unitOfWork;

        public JobExpireScheduler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Hàm này s? du?c Hangfire ho?c Quartz.NET g?i d?nh k? lúc 00:00 m?i ngày
        public void ExpireOutdatedJobs()
        {
            // BR-S01: Auto-expire job khi qua Deadline
            var today = DateTime.Now.Date;
            
            // Tìm t?t c? công vi?c dang m? (Published) nhung dã quá h?n
            var expiredJobs = _unitOfWork.Jobs.Find(j => 
                j.Status == "Published" && 
                j.Deadline.HasValue && 
                j.Deadline.Value < today
            ).ToList();

            if (expiredJobs.Any())
            {
                foreach (var job in expiredJobs)
                {
                    job.Status = "Expired";
                    _unitOfWork.Jobs.Update(job);
                }

                // Luu t?t c? thay d?i cùng 1 lúc (Transaction)
                _unitOfWork.Complete();
            }
        }
    }
}
