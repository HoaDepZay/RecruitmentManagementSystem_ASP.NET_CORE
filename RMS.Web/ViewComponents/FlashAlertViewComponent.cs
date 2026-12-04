using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class FlashAlertViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
