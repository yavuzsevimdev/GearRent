using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.Models.UserMessageViewModels
{
    public class UserMessageCreateViewModel
    {
        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(100, ErrorMessage = "Subject cannot exceed 100 characters.")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Please select a message category.")]
        public string Category { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(2000, MinimumLength = 10,
            ErrorMessage = "Message must be between 10 and 2000 characters.")]
        public string Message { get; set; }
    }
}
