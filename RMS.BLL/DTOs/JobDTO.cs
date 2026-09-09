using System;

namespace RMS.BLL.DTOs
{
    public class JobDTO
    {
        public string JobId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string Status { get; set; }
        public DateTime? Deadline { get; set; }
        public int? SalaryMin { get; set; }
        public int? SalaryMax { get; set; }
    }
}
