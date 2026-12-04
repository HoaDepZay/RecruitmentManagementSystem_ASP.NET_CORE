using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class EmployerMemberModalsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(bool isAdmin, bool isHrManager)
        {
            ViewBag.IsAdmin = isAdmin;
            ViewBag.IsHrManager = isHrManager;
            return View();
        }
    }
}
