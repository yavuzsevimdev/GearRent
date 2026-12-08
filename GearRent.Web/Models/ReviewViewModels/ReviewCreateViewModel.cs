using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.Models.ReviewViewModels
{
    public class ReviewCreateViewModel
    {
        [Required(ErrorMessage = "Please select a rating.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(100)]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Review is required.")]
        [StringLength(2000, MinimumLength = 10,
            ErrorMessage = "Review must be between 10 and 2000 characters.")]
        public string Message { get; set; }
    }
}
