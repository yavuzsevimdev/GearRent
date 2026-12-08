using Microsoft.AspNetCore.Identity;

namespace GearRent.Web.Entities
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
