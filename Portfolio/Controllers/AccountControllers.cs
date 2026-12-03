using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration _configuration;

    public AccountController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Courses");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        [FromForm] string? password)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Courses");
        }

        string? correctPassword = _configuration["Editor:Password"];

        if (string.IsNullOrWhiteSpace(correctPassword))
        {
            ModelState.AddModelError(
                string.Empty,
                "Editor password is not configured. Set Editor:Password in User Secrets.");

            return View();
        }

        if (string.IsNullOrEmpty(password))
        {
            ModelState.AddModelError(
                string.Empty,
                "Enter the editor password.");

            return View();
        }

        byte[] suppliedHash =
            SHA256.HashData(Encoding.UTF8.GetBytes(password));

        byte[] correctHash =
            SHA256.HashData(Encoding.UTF8.GetBytes(correctPassword));

        bool passwordIsCorrect =
            CryptographicOperations.FixedTimeEquals(
                suppliedHash,
                correctHash);

        if (!passwordIsCorrect)
        {
            ModelState.AddModelError(
                string.Empty,
                "Incorrect password. Please try again.");

            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, "Portfolio Editor"),
            new Claim(ClaimTypes.Role, "Editor")
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToAction("Index", "Courses");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }
}