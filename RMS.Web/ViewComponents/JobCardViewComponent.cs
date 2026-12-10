using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class JobCardModel
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string LocationName { get; set; }
        public string LocationCode { get; set; }
        public List<int> LocationIds { get; set; } = new List<int>();
        public List<int> CategoryIds { get; set; } = new List<int>();
        public string SalaryText { get; set; }
        public decimal? SalaryMax { get; set; }
        public string JobType { get; set; }
        public string LevelName { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsSaved { get; set; }
        public bool IsHot { get; set; }
        public string BadgeText { get; set; }
        public string BadgeColor { get; set; }
        /// <summary>"compact" (dùng cho Grid 2-3 cột trên Home) hoặc "detailed" (dùng cho danh sách tìm việc).</summary>
        public string Variant { get; set; } = "detailed";
    }

    public class JobCardViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(JobCardModel job)
        {
            return View(job);
        }
    }
}
