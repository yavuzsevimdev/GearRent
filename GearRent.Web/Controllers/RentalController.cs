using GearRent.Web.Entities;
using GearRent.Web.Models.RentalViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly UserManager<AppUser> _userManager;

        public RentalController(IRentalService rentalService, UserManager<AppUser> userManager)
        {
            _rentalService = rentalService;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRentalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["RentalError"] = "Please check the rental information.";
                return RedirectToAction("Detail", "Equipment", new { id = model.EquipmentId });
            }

            try
            {
                var userId = _userManager.GetUserId(User);

                if (string.IsNullOrEmpty(userId))
                    return Challenge();

                await _rentalService.CreateAsync(model, userId);

                TempData["RentalSuccess"] = "Your rental request has been submitted successfully.";

                return RedirectToAction("Detail", "Equipment", new { id = model.EquipmentId });
            }
            catch (Exception ex)
            {
                TempData["RentalError"] = ex.Message;

                return RedirectToAction("Detail", "Equipment", new { id = model.EquipmentId });
            }
        }

        [HttpGet]
        public async Task<IActionResult> MyRentals()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var rentals = await _rentalService.GetMyRentalsAsync(userId);

            return View(rentals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(string id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return Challenge();

            var cancelled = await _rentalService.CancelMyRentalAsync(id, userId);

            if (cancelled) TempData["Success"] = "Your rental request has been cancelled.";
            else TempData["Error"] = "This request could not be cancelled.";

            return RedirectToAction(nameof(MyRentals));
        }
    }
}
