using GearRent.Web.Models.ReviewViewModels;

namespace GearRent.Web.Models.HomeViewModels
{
    public class HomeTestimonialsViewModel
    {
        public ReviewCreateViewModel ReviewForm { get; set; } = new();

        public List<ReviewListViewModel> Reviews { get; set; } = new();
    }
}
