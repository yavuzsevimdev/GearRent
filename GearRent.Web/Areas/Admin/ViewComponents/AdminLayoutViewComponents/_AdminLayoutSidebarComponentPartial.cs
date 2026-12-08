using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver.Linq;

namespace GearRent.Web.Areas.Admin.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly IRentalService _rentalService;

        public _AdminLayoutSidebarComponentPartial(IRentalService rentalService)
        {
            _rentalService = rentalService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.PendingRentals = (await _rentalService.GetAllForAdminAsync()).Count(x => x.Status == RentalStatus.Pending);
            return View();
        }
    }
}
