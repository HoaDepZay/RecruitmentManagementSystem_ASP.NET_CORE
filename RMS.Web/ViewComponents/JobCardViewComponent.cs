using System;
using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class JobCardModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string LocationName { get; set; }
        public string SalaryText { get; set; }
        public string JobType { get; set; }
        public string LevelName { get; set; }
        public DateTime Deadline { get; set; }
    }

    public class JobCardViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(JobCardModel job)
        {
            return View(job);
        }
    }
}
