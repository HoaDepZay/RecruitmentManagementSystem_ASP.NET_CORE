using Microsoft.AspNetCore.Mvc;
using RMS.Core.Entities;

namespace RMS.Web.ViewComponents
{
    public class CompanyDetailSidebarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(Company model)
        {
            return View(model);
        }
    }
}
