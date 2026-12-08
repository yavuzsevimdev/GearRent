using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.Models.AccountViewModels
{
    public class ProfileUpdateViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? PhoneNumber { get; set; }
    }
}
