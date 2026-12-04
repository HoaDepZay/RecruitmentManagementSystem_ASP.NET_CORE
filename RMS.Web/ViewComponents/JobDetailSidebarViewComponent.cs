using Microsoft.AspNetCore.Mvc;
using RMS.Web.ViewModels;

namespace RMS.Web.ViewComponents
{
    public class JobDetailSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(JobDetailPageViewModel model)
        {
            return View(model ?? new JobDetailPageViewModel());
        }
    }
}
