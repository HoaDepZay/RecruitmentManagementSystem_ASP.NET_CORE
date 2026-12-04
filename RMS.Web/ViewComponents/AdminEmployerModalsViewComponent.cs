using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class AdminEmployerModalsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
