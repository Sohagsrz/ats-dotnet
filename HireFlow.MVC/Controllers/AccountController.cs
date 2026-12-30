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
    public IActionResult Login(LoginRequestDTO model, string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        var data = _authClient.Login(model);
        if (!data.Success)
        {
            ModelState.AddModelError(string.Empty, data.Error ?? "Invalid login attempt.");
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        SignInCookie(data);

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
    public IActionResult Register(RegisterRequestDTO model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var data = _authClient.Register(model);
        if (!data.Success)
        {
            ModelState.AddModelError(string.Empty, data.Error ?? "Registration failed.");
            return View(model);
        }

        SignInCookie(data);
        return RedirectToAction("Index", "Home", new { userId = data.UserId });
    }

    [HttpGet]
    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).GetAwaiter().GetResult();
        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private void SignInCookie(AuthResponseDTO auth)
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

        HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = auth.ExpiresAt
            }).GetAwaiter().GetResult();
    }
}
