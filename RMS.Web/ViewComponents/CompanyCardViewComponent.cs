using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class CompanyCardModel
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string LogoUrl { get; set; }
        public string Address { get; set; }
        public string Industry { get; set; }
        public string CompanySize { get; set; }
        public int ActiveJobsCount { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public bool IsVerified { get; set; } = true;
        public string BadgeText { get; set; }
        public string BadgeColor { get; set; }
    }

    public class CompanyCardViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(CompanyCardModel company)
        {
            return View(company);
        }
    }
}
