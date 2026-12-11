using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Entities;

namespace RMS.Web.ViewComponents
{
    public class EmployerJobFormModel
    {
        public bool IsEdit { get; set; }
        public int Id { get; set; }
        public string Title { get; set; }
        public int? LevelId { get; set; }
        public string JobType { get; set; } = "FULL_TIME";
        public int Quantity { get; set; } = 1;
        public DateTime Deadline { get; set; } = DateTime.Today.AddDays(30);
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public bool IsSalaryAgreement { get; set; }
        public string JobDescription { get; set; }
        public string Requirements { get; set; }
        public string Benefits { get; set; }
        public string EducationLevel { get; set; }
        public string ExperienceRequired { get; set; }
        public string WorkProvince { get; set; }
        public string WorkWard { get; set; }
        public string CustomCategoryName { get; set; }
        public List<int> CategoryIds { get; set; } = new();
        public List<int> SubCategoryIds { get; set; } = new();
        public List<int> LocationIds { get; set; } = new();

        public List<Category> Categories { get; set; } = new();
        public List<SubCategory> SubCategories { get; set; } = new();
        public List<Location> Locations { get; set; } = new();
        public List<Level> Levels { get; set; } = new();
    }

    public class EmployerJobFormViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(EmployerJobFormModel model)
        {
            return View(model ?? new EmployerJobFormModel());
        }
    }
}
