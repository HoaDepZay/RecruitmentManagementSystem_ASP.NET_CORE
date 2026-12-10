using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;

namespace RMS.Web.ViewComponents
{
    public class AdminDashboardChartsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(AdminDashboardAnalyticsDto model)
        {
            return View(model);
        }
    }
}
