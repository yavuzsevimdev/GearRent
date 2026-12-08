using GearRent.Web.Areas.Admin.Models.Dashboard;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace GearRent.Web.Areas.Admin.ViewComponents.DashboardViewComponents
{
    public class _DashboardIndexHeaderComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke(DashboardFilterViewModel model)
        {
            return View(model);
        }
    }
}
