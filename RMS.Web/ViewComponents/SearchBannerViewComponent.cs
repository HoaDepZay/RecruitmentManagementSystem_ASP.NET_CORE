using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Entities;

namespace RMS.Web.ViewComponents
{
    public class SearchBannerModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Keyword { get; set; } = "";
        public int? SelectedLocationId { get; set; }
        public int? SelectedCategoryId { get; set; }
        public bool Compact { get; set; } = false;
        public List<Location> Locations { get; set; } = new List<Location>();
        public List<Category> Categories { get; set; } = new List<Category>();
    }

    public class SearchBannerViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(SearchBannerModel model)
        {
            return View(model ?? new SearchBannerModel());
        }
    }
}
