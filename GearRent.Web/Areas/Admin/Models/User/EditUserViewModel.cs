using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.Areas.Admin.Models.User
{
    public class EditUserViewModel
    {
        [Required]
        public string Id { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; }

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        public string? PhoneNumber { get; set; }

        // Sadece ekranda göstermek için
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool EmailConfirmed { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();
    }
}
