using GearRent.Web.Entities;
using GearRent.Web.Models.AccountViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly IActivityLogService _activityLogService;

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IEmailService emailService, IActivityLogService activityLogService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _activityLogService = activityLogService;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(model);
            }

            var user = new AppUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);

                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "User");

            await _activityLogService.CreateAsync(new ActivityLog
            {
                ActivityType = "CustomerRegistered",
                ActorUserId = user.Id,
                ActorName = user.FullName,
                CustomerId = user.Id,
                CustomerName = user.FullName
            });

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var confirmationLink = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, token }, Request.Scheme);

            var emailMessage = $@"
            <h2>Welcome to GearRent!</h2>
            <p>Thank you for creating an account.</p>
            <p>Please confirm your email address by clicking below:</p>
            <a href='{System.Net.WebUtility.HtmlEncode(confirmationLink)}'>
                Confirm Email Address
            </a>
            <p>If you did not create this account, you can ignore this email.</p>
";

            await _emailService.SendEmailAsync(user.Email, "Confirm Your GearRent Account", emailMessage);

            return RedirectToAction(nameof(RegisterConfirmation));
        }

        [HttpGet]
        public IActionResult RegisterConfirmation()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return View("Error");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return View("Error");

            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (!result.Succeeded)
                return View("Error");

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(model);
            }

            // Şifre kontrolü ve Identity Lockout mekanizması
            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                model.Password,
                lockoutOnFailure: true
            );

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Your account has been temporarily locked."
                );

                return View(model);
            }

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid login attempt."
                );

                return View(model);
            }

            // Admin tarafından pasif yapılmış hesapları engelle
            if (!user.IsActive)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Your account is inactive. Please contact support."
                );

                return View(model);
            }

            // E-posta doğrulama kontrolü
            if (!user.EmailConfirmed)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Please confirm your email address before logging in."
                );

                return View(model);
            }

            // Başarılı giriş
            await _signInManager.SignInAsync(user, model.RememberMe);

            if (!string.IsNullOrEmpty(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Settings()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var model = new AccountSettingsViewModel
            {
                FullName = user.FullName,
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                AccountId = user.Id,
                EmailConfirmed = user.EmailConfirmed,
                CreatedDate = user.CreatedDate,
                Role = "User"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(ProfileUpdateViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["SettingsError"] = "Please check the information you entered.";
                return RedirectToAction(nameof(Settings));
            }

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                TempData["SettingsError"] = string.Join(
                    " ",
                    result.Errors.Select(x => x.Description)
                );

                return RedirectToAction(nameof(Settings));
            }

            TempData["SettingsSuccess"] = "Your profile has been updated successfully.";

            return RedirectToAction(nameof(Settings));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> ChangePassword(AccountSettingsViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            if (string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                string.IsNullOrWhiteSpace(model.NewPassword) ||
                string.IsNullOrWhiteSpace(model.ConfirmNewPassword))
            {
                TempData["PasswordError"] = "Please fill in all password fields.";
                return RedirectToAction(nameof(Settings));
            }

            if (model.NewPassword.Length < 8)
            {
                TempData["PasswordError"] = "New password must contain at least 8 characters.";
                return RedirectToAction(nameof(Settings));
            }

            if (model.NewPassword != model.ConfirmNewPassword)
            {
                TempData["PasswordError"] = "New passwords do not match.";
                return RedirectToAction(nameof(Settings));
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword
            );

            if (!result.Succeeded)
            {
                TempData["PasswordError"] = string.Join(" ", result.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(Settings));
            }

            await _signInManager.RefreshSignInAsync(user);

            TempData["PasswordSuccess"] = "Your password has been changed successfully.";

            return RedirectToAction(nameof(Settings));
        }
    }
}
