using System;
using System.Collections.Generic;

namespace RMS.Web.Areas.Admin.Models
{
    public class EmployerRequestItemDto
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
        public string Status { get; set; } // PENDING, APPROVED, REJECTED, BLOCKED
        public string RejectionReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public int? OwnerUserId { get; set; }
        public string OwnerEmail { get; set; }
        public bool OwnerEmailVerified { get; set; }
        public string OwnerStatus { get; set; }
        public int TotalJobs { get; set; }
    }

    public class EmployerRequestIndexViewModel
    {
        public List<EmployerRequestItemDto> Companies { get; set; } = new();
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int BlockedCount { get; set; }
        public int AllCount { get; set; }
        public string CurrentStatus { get; set; } = "PENDING";
        public string SearchQuery { get; set; }
    }

    public class JobReportItemDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string JobTitle { get; set; }
        public string CompanyName { get; set; }
        public string JobStatus { get; set; }
        public DateTime? JobDeadline { get; set; }

        public int? ReporterUserId { get; set; }
        public string ReporterEmail { get; set; }
        public string ReporterName { get; set; }

        public string Reason { get; set; } // FRAUD, INACCURATE, FEES, INAPPROPRIATE, EXPIRED, OTHER
        public string ReasonText { get; set; }
        public string Description { get; set; }
        public string Status { get; set; } // PENDING, RESOLVED, DISMISSED
        public string AdminNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }

    public class JobReportIndexViewModel
    {
        public List<JobReportItemDto> Reports { get; set; } = new();
        public int PendingCount { get; set; }
        public int ResolvedCount { get; set; }
        public int DismissedCount { get; set; }
        public int AllCount { get; set; }
        public string CurrentStatus { get; set; } = "PENDING";
        public string SearchQuery { get; set; }
    }
}
