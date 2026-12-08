using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.LayoutViewComponents
{
    public class _LayoutHeaderComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
