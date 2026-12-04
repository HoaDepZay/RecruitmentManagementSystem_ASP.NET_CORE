using Microsoft.AspNetCore.Mvc;
using RMS.Web.ViewModels;

namespace RMS.Web.ViewComponents
{
    public class HomeTopBrandsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(HomePageViewModel model)
        {
            return View(model);
        }
    }
}
