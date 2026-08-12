using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SmokinPanSite.Models;
using SmokinPanSite.Options;

namespace SmokinPanSite.Controllers;

// Đăng nhập/đăng xuất cho tài khoản admin duy nhất (Cookie Authentication).
// Last modified: 2026-08-12
[Route("admin")]
public class AdminAccountController : Controller
{
    private readonly AdminCredentialsOptions _credentials;
    private readonly IPasswordHasher<object> _passwordHasher;

    public AdminAccountController(IOptions<AdminCredentialsOptions> credentials, IPasswordHasher<object> passwordHasher)
    {
        _credentials = credentials.Value;
        _passwordHasher = passwordHasher;
    }

    [HttpGet("login")]
    public IActionResult Login() => View(new AdminLoginViewModel());

    // Kiểm tra username + password hash, thiết lập cookie xác thực nếu đúng.
    // Last modified: 2026-08-12
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var usernameMatches = string.Equals(model.Username, _credentials.Username, StringComparison.Ordinal);
        var passwordResult = _passwordHasher.VerifyHashedPassword(new object(), _credentials.PasswordHash, model.Password);

        if (!usernameMatches || passwordResult == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Sai tài khoản hoặc mật khẩu");
            return View(model);
        }

        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, model.Username) },
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "AdminBookings");
    }

    // Xoá cookie xác thực admin.
    // Last modified: 2026-08-12
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
