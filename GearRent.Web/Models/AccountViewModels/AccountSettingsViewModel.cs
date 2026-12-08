using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.Models.AccountViewModels
{
    public class AccountSettingsViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? PhoneNumber { get; set; }

        // Account Information

        public string Email { get; set; }

        public string AccountId { get; set; }

        public bool EmailConfirmed { get; set; }

        public DateTime CreatedDate { get; set; }

        public string Role { get; set; }

        // Change Password

        public string? CurrentPassword { get; set; }

        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters.")]
        public string? NewPassword { get; set; }

        [Compare(nameof(NewPassword),
            ErrorMessage = "Passwords do not match.")]
        public string? ConfirmNewPassword { get; set; }
    }
}
