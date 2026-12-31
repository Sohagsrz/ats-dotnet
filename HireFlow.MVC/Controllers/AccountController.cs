using HireFlow.Common.DTOs.Auth;
using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HireFlow.MVC.Controllers;

public class AccountController : Controller
{
    private readonly AuthApiClient _authClient;

    public AccountController(AuthApiClient authClient)
    {
        _authClient = authClient;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginRequestDTO());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequestDTO model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        var (success, data, error) = await _authClient.LoginAsync(model);
        if (!success || data == null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Invalid login attempt.");
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        await SignInCookieAsync(data);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return data.Role switch
        {
            UserRoles.Admin => RedirectToAction("Index", "Admin"),
            UserRoles.Recruiter => RedirectToAction("Dashboard", "Recruiter"),
            UserRoles.HiringManager => RedirectToAction("Index", "Dashboard"),
            _ => RedirectToAction("Index", "Home", new { userId = data.UserId })
        };
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View(new RegisterRequestDTO());
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterRequestDTO model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (success, data, error) = await _authClient.RegisterAsync(model);
        if (!success || data == null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Registration failed.");
            return View(model);
        }

        await SignInCookieAsync(data);
        return RedirectToAction("Index", "Home", new { userId = data.UserId });
    }

    [HttpGet]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private async Task SignInCookieAsync(AuthResponseDTO auth)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, auth.UserId),
            new(ClaimTypes.Name, auth.FullName),
            new(ClaimTypes.Email, auth.Email),
            new(ClaimTypes.Role, auth.Role),
            new("AccessToken", auth.Token)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = auth.ExpiresAt
            });
    }
}
