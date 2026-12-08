using GearRent.Web.Models.HomeViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.HomeViewComponents
{
    public class _HomeSendReviewComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var model = new HomeTestimonialsViewModel();

            return View(model);
        }
    }
}
