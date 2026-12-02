using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RMS.BLL.DTOs
{
    public class CompanyProfileDto
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string TaxCode { get; set; }
        public string Address { get; set; }
        public string Website { get; set; }
        public string Phone { get; set; }
        public string ContactName { get; set; }
        public string LogoUrl { get; set; }
        public string BusinessLicenseUrl { get; set; }
        public string Status { get; set; }
        public string RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class SaveCompanyProfileDto
    {
        [Required(ErrorMessage = "Vui lòng nhập tên công ty.")]
        [StringLength(255)]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã số thuế.")]
        [StringLength(50)]
        public string TaxCode { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ trụ sở.")]
        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(255)]
        public string Website { get; set; }

        [StringLength(50)]
        public string Phone { get; set; }

        [StringLength(255)]
        public string ContactName { get; set; }

        [StringLength(500)]
        public string LogoUrl { get; set; }

        [StringLength(500)]
        public string BusinessLicenseUrl { get; set; }
    }

    public class EmployerDashboardDto
    {
        public string CompanyName { get; set; }
        public string CompanyStatus { get; set; }
        public int OpenJobsCount { get; set; }
        public int ClosedJobsCount { get; set; }
        public int ExpiredJobsCount { get; set; }
        public int TotalJobsCount { get; set; }

        public int MonthlyApplicationsCount { get; set; }
        public int TotalApplicationsCount { get; set; }
        public int PendingCount { get; set; }
        public int ViewedCount { get; set; }
        public int InterviewCount { get; set; }
        public int RejectedCount { get; set; }
        public double InterviewConversionRate { get; set; }
        public int TeamMembersCount { get; set; }

        public List<string> DailyLabels { get; set; } = new List<string>();
        public List<int> DailyCounts { get; set; } = new List<int>();

        public List<TopJobStatDto> TopJobs { get; set; } = new List<TopJobStatDto>();
        public List<JobApplicationItemDto> RecentApplications { get; set; } = new List<JobApplicationItemDto>();
    }

    public class TopJobStatDto
    {
        public int JobId { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }
        public DateTime Deadline { get; set; }
        public int TotalApplicants { get; set; }
        public int InterviewCount { get; set; }
        public double ConversionRate { get; set; }
    }
}
