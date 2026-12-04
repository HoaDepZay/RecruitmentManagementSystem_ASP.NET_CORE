using Microsoft.AspNetCore.Mvc;
using RMS.Web.ViewModels;

namespace RMS.Web.ViewComponents
{
    public class DropdownViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(DropdownViewModel model)
        {
            return View(model ?? new DropdownViewModel());
        }
    }
}
