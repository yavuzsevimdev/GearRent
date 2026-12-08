using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.HomeViewComponents
{
    public class _HomeHowItWorksComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
