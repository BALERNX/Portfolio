using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace Portfolio.Controllers;

public class AccountController : Controller
{
    private readonly IConfiguration _cfg;
    public AccountController(IConfiguration cfg) => _cfg = cfg;

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string password, string? returnUrl)
    {
        var expected = _cfg["Editor:Password"];
        if (string.IsNullOrEmpty(expected))
        {
            ModelState.AddModelError("", "Editor password is not configured (Editor:Password).");
            return View();
        }

        bool ok = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(password ?? ""), Encoding.UTF8.GetBytes(expected));
        if (!ok)
        {
            ModelState.AddModelError("", "Wrong password.");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        var identity = new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.Name, "Editor") },
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Projects");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }
}