using Microsoft.AspNetCore.Mvc;
using RMS.Web.ViewModels;

namespace RMS.Web.ViewComponents
{
    public class CategoryTileViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(CategorySummaryItem category)
        {
            return View(category);
        }
    }
}
