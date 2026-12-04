using Microsoft.AspNetCore.Mvc;
using RMS.Web.Areas.Employer.ViewModels;

namespace RMS.Web.ViewComponents
{
    public class EmployerCandidateModalsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(EmployerCandidateDetailViewModel model)
        {
            return View(model);
        }
    }
}
