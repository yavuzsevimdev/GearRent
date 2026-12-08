using GearRent.Web.Models.HomeViewModels;
using GearRent.Web.Models.ReviewViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.HomeViewComponents
{
    public class _HomeTestimonialsComponentPartial : ViewComponent
    {
        private readonly IReviewService _reviewService;

        public _HomeTestimonialsComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var reviews = await _reviewService.GetApprovedReviewsAsync();

            var model = new HomeTestimonialsViewModel
            {
                Reviews = reviews.Select(x => new ReviewListViewModel
                {
                    Id = x.Id,
                    UserName = x.UserName,
                    Subject = x.Subject,
                    Message = x.Message,
                    Rating = x.Rating,
                    CreatedDate = x.CreatedDate
                }).ToList()
            };

            return View(model);
        }
    }
}