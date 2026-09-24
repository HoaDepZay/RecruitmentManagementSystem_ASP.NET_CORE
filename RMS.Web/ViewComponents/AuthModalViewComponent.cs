using Microsoft.AspNetCore.Mvc;
namespace RMS.Web.ViewComponents
{
    public class AuthModalViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
