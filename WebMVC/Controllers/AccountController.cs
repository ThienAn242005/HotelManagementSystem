using Application.DTOs;
using Application.Helpers;
using Application.Interfaces.IServices;
using Domain.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace WebMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly ICustomerService _customerService;
        private readonly IEmailService _emailService;
        private readonly ICountryService _countryService;
        private readonly IAuditLogService _auditLogService;
        private readonly IExternalLoginService _externalLoginService;
        public AccountController(
            IUserService userService,
            ICustomerService customerService,
            IEmailService emailService,
            ICountryService countryService,
            IAuditLogService auditLogService,
            IExternalLoginService externalLoginService)
        {
            _userService = userService;
            _customerService = customerService;
            _emailService = emailService;
            _countryService = countryService;
            _auditLogService = auditLogService;
            _externalLoginService = externalLoginService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _userService.LoginAsync(username, password);
            if (user == null)
            {
                await _auditLogService.LogAsync(
                    "LoginFail",
                    "Auth",
                    username,
                    HttpContext.Connection.RemoteIpAddress?.ToString());

                ModelState.AddModelError("password", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role.ToString());

            await _auditLogService.LogAsync(
            "OTPVerifyFail",
            "Auth",
            user?.Username,
            HttpContext.Connection.RemoteIpAddress?.ToString());

            if (user.Role == UserRole.Customer)
            {
                var customer = await _customerService.GetByEmailAsync(user.Email);
                if (customer != null)
                    HttpContext.Session.SetInt32("CustomerId", customer.Id);

                return RedirectToAction("Index", "Profile", new { area = "Customer" });
            }

            return user.Role switch
            {
                UserRole.Admin => RedirectToAction("Index", "AdminDashboard", new { area = "Admin" }),
                UserRole.Staff => RedirectToAction("Index", "Booking", new { area = "Staff" }),
                _ => RedirectToAction("Index", "Room", new { area = "Customer" })
            };
        }
        [HttpGet]
        public IActionResult ExternalLogin(string provider)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback));
            var props = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(props, provider);
        }
        public async Task<IActionResult> ExternalLoginCallback()
        {
            var result = await HttpContext.AuthenticateAsync("Google");

            if (!result.Succeeded)
                return RedirectToAction(nameof(Login));

            var principal = result.Principal;

            var provider = "Google";
            var providerKey = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = principal?.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(providerKey))
                return RedirectToAction(nameof(Login));

            var user = await _externalLoginService.LoginOrCreateAsync(
                provider,
                providerKey,
                email
            );

            var fullName =
                principal?.FindFirst(ClaimTypes.Name)?.Value
                ?? user.Username
                ?? user.Email
                ?? "Google User";

            if (user.Role == UserRole.Customer)
            {
                var customer = await _customerService.GetByUserIdAsync(user.Id);

                if (customer == null)
                {
                    await _customerService.AddAsync(new CustomerDto
                    {
                        UserId = user.Id,
                        Email = user.Email,
                        FullName = fullName,
                        PhoneNumber = "0000000000",
                        IdentityNumber = $"EXT-{Guid.NewGuid():N}".Substring(0, 12)
                    });

                    customer = await _customerService.GetByUserIdAsync(user.Id);
                }

                HttpContext.Session.SetInt32("CustomerId", customer.Id);
            }

            await SignInUser(user);

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role.ToString());

            return RedirectToAction("Index", "Profile", new { area = "Customer" });
        }



        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Countries = _countryService.GetAll();
            return View(new CustomerDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(CustomerDto customerDto, string username, string password)
        {
            customerDto.PhoneNumber =
                PhoneHelper.NormalizeVNPhone(customerDto.PhoneNumber);

            ModelState.Clear();
            TryValidateModel(customerDto);

            if (!ModelState.IsValid)
            {
                ViewBag.Countries = _countryService.GetAll();
                return View(customerDto);
            }

            try
            {
                var userId = await _userService.AddAndGetIdAsync(new UserDto
                {
                    Username = username,
                    Password = password,
                    Email = customerDto.Email,
                    Role = UserRole.Customer,
                    IsActive = true
                });

                customerDto.UserId = userId;
                await _customerService.AddAsync(customerDto);

                await _auditLogService.LogAsync(
                    "Register",
                    "User",
                    username,
                    HttpContext.Connection.RemoteIpAddress?.ToString());

                TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập.";
                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                ViewBag.Countries = _countryService.GetAll();
                TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
                return View(customerDto);
            }
        }

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["Error"] = "Email không hợp lệ.";
                return RedirectToAction(nameof(ForgotPassword));
            }

            var user = await _userService.GetByEmailAsync(email);
            if (user != null)
            {
                var otp = await _userService.GeneratePasswordResetTokenAsync(user.Id);
                await _emailService.SendPasswordResetEmailAsync(user.Email, otp);

                await _auditLogService.LogAsync(
                    "OTPRequest",
                    "Auth",
                    user.Username,
                    HttpContext.Connection.RemoteIpAddress?.ToString());
            }

            TempData["Success"] = "Mã xác nhận đã được gửi, vui lòng kiểm tra hộp thư";
            return RedirectToAction(nameof(ResetPassword), new { email });
        }

        [HttpGet]
        public IActionResult ResetPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction(nameof(Login));

            return View(new ResetPasswordDto { Email = email });
        }

        [HttpPost]
        public async Task<IActionResult> VerifyResetToken([FromBody] ResetPasswordDto model)
        {
            var valid = await _userService.VerifyResetTokenAsync(model.Email, model.Token);

            if (!valid)
            {
                await _auditLogService.LogAsync(
                    "OTPVerifyFail",
                    "Auth",
                    model.Email,
                    HttpContext.Connection.RemoteIpAddress?.ToString());
            }

            return Json(new { success = valid });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPasswordConfirm(ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
                return View("ResetPassword", model);

            var success = await _userService.ResetPasswordAsync(
                model.Email,
                model.Token,
                model.NewPassword);

            if (!success)
            {
                TempData["Error"] = "Không thể đặt lại mật khẩu.";
                return View("ResetPassword", model);
            }

            await _auditLogService.LogAsync(
                "PasswordChanged",
                "User",
                model.Email,
                HttpContext.Connection.RemoteIpAddress?.ToString());

            TempData["Success"] = "Đặt lại mật khẩu thành công. Vui lòng đăng nhập.";
            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            string currentPassword,
            string newPassword,
            string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                TempData["Error"] = "Xác nhận mật khẩu không khớp.";
                return RedirectToAction("Index", "Profile", new { area = "Customer" });
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var result = await _userService.ChangePasswordAsync(
                userId,
                currentPassword,
                newPassword);

            if (result)
            {
                await _auditLogService.LogAsync(
                    "PasswordChanged",
                    "User",
                    User.Identity?.Name,
                    HttpContext.Connection.RemoteIpAddress?.ToString());
            }

            TempData[result ? "Success" : "Error"] =
                result ? "Đổi mật khẩu thành công." : "Mật khẩu hiện tại không đúng.";

            return RedirectToAction("Index", "Profile", new { area = "Customer" });
        }
        private async Task SignInUser(Domain.Entity.User user)
        {
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username ?? user.Email ?? ""),
        new Claim(ClaimTypes.Email, user.Email ?? ""),
        new Claim(ClaimTypes.Role, user.Role.ToString())
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));
        }


        public async Task<IActionResult> Logout()
        {
            await _auditLogService.LogAsync(
                "Logout",
                "Auth",
                User.Identity?.Name,
                HttpContext.Connection.RemoteIpAddress?.ToString());

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
