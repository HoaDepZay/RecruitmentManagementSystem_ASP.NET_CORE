using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.ViewComponents
{
    public class GoogleAuthButtonModel
    {
        public string Label { get; set; } = "Tiếp tục với Google";
        public string ReturnUrl { get; set; }
        public bool Compact { get; set; } = false;
    }

    public class GoogleAuthButtonViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(GoogleAuthButtonModel model)
        {
            return View(model ?? new GoogleAuthButtonModel());
        }
    }
}
