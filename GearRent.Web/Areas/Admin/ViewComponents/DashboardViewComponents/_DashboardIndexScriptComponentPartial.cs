using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.ViewComponents.DashboardViewComponents
{
    public class _DashboardIndexScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
