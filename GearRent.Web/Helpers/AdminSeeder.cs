using GearRent.Web.Entities;
using Microsoft.AspNetCore.Identity;

namespace GearRent.Web.Helpers
{
    public class AdminSeeder
    {
        public static async Task SeedAdminAsync(
            UserManager<AppUser> userManager,
            IConfiguration configuration)
        {
            var email = configuration["AdminSettings:Email"];
            var password = configuration["AdminSettings:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Admin email and password must be configured."
                );
            }

            var admin = await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new AppUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "GearRent Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, password);

                if (!result.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ", result.Errors.Select(e => e.Description))
                    );
                }
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

                if (!roleResult.Succeeded)
                {
                    throw new Exception(
                        string.Join(", ", roleResult.Errors.Select(e => e.Description))
                    );
                }
            }
        }
    }
}