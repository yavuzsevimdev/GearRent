using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentalService;
        private readonly UserManager<AppUser> _userManager;

        public RentalController(IRentalService rentalService, UserManager<AppUser> userManager)
        {
            _rentalService = rentalService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var rentals = await _rentalService.GetAllForAdminAsync();

            return View(rentals);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            var rental = await _rentalService.GetByIdForAdminAsync(id);

            if (rental == null)
                return NotFound();

            return View(rental);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Approve(string id, string? adminNote) => Review(id, RentalStatus.Approved, adminNote);

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Reject(string id, string adminNote) => Review(id, RentalStatus.Rejected, adminNote);

        [HttpPost, ValidateAntiForgeryToken]
        public Task<IActionResult> Complete(string id) => Review(id, RentalStatus.Completed, null);

        private async Task<IActionResult> Review(string id, RentalStatus status, string? note)
        {
            if (status == RentalStatus.Rejected &&
                string.IsNullOrWhiteSpace(note))
            {
                TempData["Error"] = "A rejection note is required.";
                return RedirectToAction(nameof(Index));
            }

            var actorUserId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(actorUserId))
                return Challenge();

            var (success, message) = await _rentalService.ReviewAsync(
                id,
                status,
                note?.Trim(),
                actorUserId);

            TempData[success ? "Success" : "Error"] = message;

            return RedirectToAction(nameof(Index));
        }
    }
}
