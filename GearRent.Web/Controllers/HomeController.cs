using GearRent.Web.DTOs.Review;
using GearRent.Web.Models.HomeViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GearRent.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IReviewService _reviewService;

        public HomeController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendReview(HomeTestimonialsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = "Please check the information you entered.";
                return RedirectToAction(nameof(Index));
            }

            var dto = new CreateReviewDto
            {
                UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                UserName = User.Identity?.Name ?? "Unknown",
                Subject = model.ReviewForm.Subject,
                Message = model.ReviewForm.Message,
                Rating = model.ReviewForm.Rating
            };

            await _reviewService.CreateAsync(dto);

            TempData["ReviewSuccess"] =
                "Your review has been submitted and is waiting for approval.";

            return RedirectToAction(nameof(Index));
        }
    }
}