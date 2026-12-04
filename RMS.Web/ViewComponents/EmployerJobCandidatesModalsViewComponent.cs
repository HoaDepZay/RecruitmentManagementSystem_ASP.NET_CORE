using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class EmployerJobCandidatesModalsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int jobId)
        {
            return View(jobId);
        }
    }
}
