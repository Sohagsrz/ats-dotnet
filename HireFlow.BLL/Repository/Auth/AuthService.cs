using HireFlow.BLL.Repository.Admin;
using HireFlow.Common.DTOs.Auth;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HireFlow.BLL.Repository.Auth;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly IAuditLogService _auditLogService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        IAuditLogService auditLogService)
    {
        _userManager = userManager;
        _configuration = configuration;
        _auditLogService = auditLogService;
    }

    public async Task<(bool Success, AuthResponseDTO? Response, string? Error)> LoginAsync(LoginRequestDTO request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user == null)
        {
            return (false, null, "Invalid email or password.");
        }

        if (!user.IsActive)
        {
            return (false, null, "Your account is deactivated. Please contact an administrator.");
        }

        var validPassword = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!validPassword)
        {
            return (false, null, "Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? UserRoles.Applicant;

        await _auditLogService.LogAsync(user.Id, "Login", "ApplicationUser", user.Id, $"User {user.Email} logged in ({role})");

        return (true, BuildAuthResponse(user, role), null);
    }

    public async Task<(bool Success, AuthResponseDTO? Response, string? Error)> RegisterAsync(RegisterRequestDTO request)
    {
        var email = request.Email.Trim();
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing != null)
        {
            return (false, null, "An account with this email already exists.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = string.Join("; ", createResult.Errors.Select(e => e.Description));
            return (false, null, errors);
        }

        await _userManager.AddToRoleAsync(user, UserRoles.Applicant);
        await _auditLogService.LogAsync(user.Id, "Register", "ApplicationUser", user.Id, $"New applicant registered: {user.Email}");

        return (true, BuildAuthResponse(user, UserRoles.Applicant), null);
    }

    private AuthResponseDTO BuildAuthResponse(ApplicationUser user, string role)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"] ?? "HireFlowSuperSecretDevelopmentKey_ChangeInProduction_2026!";
        var issuer = jwtSection["Issuer"] ?? "HireFlow.API";
        var audience = jwtSection["Audience"] ?? "HireFlow.Clients";
        var expiresAt = DateTime.UtcNow.AddHours(12);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Role, role)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials);

        return new AuthResponseDTO
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = role,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt
        };
    }
}
