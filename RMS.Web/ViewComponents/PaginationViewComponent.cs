using Microsoft.AspNetCore.Mvc;
using RMS.Web.Models;

namespace RMS.Web.ViewComponents
{
    public class PaginationViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(PaginationViewModel model)
        {
            return View(model ?? new PaginationViewModel());
        }
    }
}
