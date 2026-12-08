using GearRent.Web.Areas.Admin.Models.User;
using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IRentalService _rentalService;
        private readonly IActivityLogService _activityLogService;

        public UserController(UserManager<AppUser> userManager, IRentalService rentalService, IActivityLogService activityLogService, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _rentalService = rentalService;
            _activityLogService = activityLogService;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users
                .OrderByDescending(x => x.CreatedDate)
                .ToList();

            // Admin rolündeki kullanıcıları tek sorguyla al
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            ViewBag.AdminIds = admins.Select(x => x.Id).ToHashSet();

            return View(users);
        }

        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            // Identity üzerinden kullanıcıyı getir
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            // Kullanıcının rollerini getir
            var roles = await _userManager.GetRolesAsync(user);

            // Kullanıcının kiralama geçmişini getir
            var rentals = await _rentalService.GetUserRentalsForAdminAsync(id);

            // Kullanıcıyla ilişkili aktivite kayıtlarını getir
            var activities = await _activityLogService.GetUserActivitiesAsync(id);

            var model = new UserDetailViewModel
            {
                User = user,
                Roles = roles,
                Rentals = rentals,
                Activities = activities,

                TotalRentals = rentals.Count,

                PendingRentals = rentals.Count(x => x.Status == RentalStatus.Pending),
                ApprovedRentals = rentals.Count(x => x.Status == RentalStatus.Approved),
                RejectedRentals = rentals.Count(x => x.Status == RentalStatus.Rejected),
                CancelledRentals = rentals.Count(x => x.Status == RentalStatus.Cancelled),
                CompletedRentals = rentals.Count(x => x.Status == RentalStatus.Completed),

                TotalRentalAmount = rentals.Sum(x => x.TotalPrice)
            };

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new EditUserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                UserName = user.UserName,
                CreatedDate = user.CreatedDate,
                EmailConfirmed = user.EmailConfirmed,
                Roles = roles
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
                return NotFound();

            // Güncellenmesine izin verilen alanlar
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "User information updated successfully.";

                return RedirectToAction("Detail", new { id = user.Id });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            // Hata durumunda salt okunur alanları yeniden doldur
            model.Email = user.Email;
            model.UserName = user.UserName;
            model.CreatedDate = user.CreatedDate;
            model.EmailConfirmed = user.EmailConfirmed;
            model.Roles = await _userManager.GetRolesAsync(user);

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ManageRoles(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);

            var model = new ManageRolesViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                CurrentRoles = currentRoles.ToList(),
                SelectedRole = currentRoles.FirstOrDefault() ?? "User"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageRoles(ManageRolesViewModel model)
        {
            if (string.IsNullOrEmpty(model.UserId))
                return NotFound();

            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
                return NotFound();

            // Sadece sistemde tanımlı roller atanabilir.
            var allowedRoles = new[] { "Admin", "User" };

            if (!allowedRoles.Contains(model.SelectedRole))
            {
                TempData["Error"] = "Geçersiz rol seçimi.";
                return RedirectToAction(nameof(ManageRoles), new { id = model.UserId });
            }

            var roleExists = await _roleManager.RoleExistsAsync(model.SelectedRole);

            if (!roleExists)
            {
                TempData["Error"] = "Seçilen rol sistemde bulunamadı.";
                return RedirectToAction(nameof(ManageRoles), new { id = model.UserId });
            }

            var currentRoles = await _userManager.GetRolesAsync(user);

            // Kullanıcı zaten seçilen role sahipse işlem yapmaya gerek yok.
            if (currentRoles.Count == 1 && currentRoles.Contains(model.SelectedRole))
            {
                TempData["Info"] = "Kullanıcının rolü zaten seçili durumda.";
                return RedirectToAction(nameof(ManageRoles), new { id = model.UserId });
            }

            // Son Admin'in Admin rolünü kaldırmasını engelle.
            if (currentRoles.Contains("Admin") && model.SelectedRole != "Admin")
            {
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

                if (adminUsers.Count <= 1)
                {
                    TempData["Error"] = "Sistemdeki son Admin kullanıcısının rolü değiştirilemez.";
                    return RedirectToAction(nameof(ManageRoles), new { id = model.UserId });
                }
            }

            // Yeni rolü önce ekle.
            var addResult = await _userManager.AddToRoleAsync(user, model.SelectedRole);

            if (!addResult.Succeeded)
            {
                TempData["Error"] = string.Join(" ", addResult.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(ManageRoles), new { id = model.UserId });
            }

            // Eski rolleri kaldır.
            var rolesToRemove = currentRoles
                .Where(role => role != model.SelectedRole)
                .ToList();

            if (rolesToRemove.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);

                if (!removeResult.Succeeded)
                {
                    // Eski roller kaldırılamadıysa yeni eklenen rolü geri almayı dene.
                    await _userManager.RemoveFromRoleAsync(user, model.SelectedRole);

                    TempData["Error"] = string.Join(" ", removeResult.Errors.Select(x => x.Description));

                    return RedirectToAction(nameof(ManageRoles), new { id = model.UserId });
                }
            }

            TempData["Success"] = "Kullanıcının rolü başarıyla güncellendi.";

            return RedirectToAction(nameof(ManageRoles), new { id = model.UserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["Error"] = "You cannot change your own account status.";
                return RedirectToAction(nameof(Index));
            }

            if (user.IsActive && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");

                if (admins.Count(x => x.IsActive) <= 1)
                {
                    TempData["Error"] = "The last active Admin cannot be deactivated.";
                    return RedirectToAction(nameof(Index));
                }
            }

            user.IsActive = !user.IsActive;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                TempData["Error"] = string.Join(", ",
                    result.Errors.Select(x => x.Description));

                return RedirectToAction(nameof(Index));
            }

            await _userManager.UpdateSecurityStampAsync(user);

            TempData["Success"] = user.IsActive
                ? "User account activated successfully."
                : "User account deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            // Admin kendi hesabını silemesin
            var currentUserId = _userManager.GetUserId(User);

            if (currentUserId == user.Id)
            {
                TempData["Error"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(Index));
            }

            // Son Admin hesabının silinmesini engelle
            var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (isAdmin)
            {
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

                if (adminUsers.Count <= 1)
                {
                    TempData["Error"] = "You cannot delete the last administrator.";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Kullanıcının kiralama geçmişini kontrol et
            var rentals = await _rentalService.GetUserRentalsForAdminAsync(user.Id);

            if (rentals.Any())
            {
                TempData["Error"] =
                    "This user has rental history. Deactivate the account instead of deleting it.";

                return RedirectToAction(nameof(Index));
            }

            // Kullanıcıyı Identity üzerinden sil
            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "User deleted successfully.";
            }
            else
            {
                TempData["Error"] = string.Join(
                    " ",
                    result.Errors.Select(x => x.Description)
                );
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
