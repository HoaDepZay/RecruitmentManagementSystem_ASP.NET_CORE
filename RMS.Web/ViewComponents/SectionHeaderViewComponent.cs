using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class SectionHeaderModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string BadgeText { get; set; }
        public string BadgeTone { get; set; } = "emerald"; // emerald | amber
        public string ViewAllUrl { get; set; } = "/Job";
        public string ViewAllLabel { get; set; } = "Xem tất cả";
    }

    public class SectionHeaderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(SectionHeaderModel model)
        {
            return View(model);
        }
    }
}
