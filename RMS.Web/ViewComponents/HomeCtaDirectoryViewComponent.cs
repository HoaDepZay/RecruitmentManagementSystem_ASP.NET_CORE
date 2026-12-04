using Microsoft.AspNetCore.Mvc;
using RMS.Web.ViewModels;

namespace RMS.Web.ViewComponents
{
    public class HomeCtaDirectoryViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(HomePageViewModel model)
        {
            return View(model ?? new HomePageViewModel());
        }
    }
}
