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

    public AuthResponseDTO Login(LoginRequestDTO request)
    {
        var user = _userManager.FindByEmailAsync(request.Email.Trim()).GetAwaiter().GetResult();
        if (user == null)
        {
            return new AuthResponseDTO { Success = false, Error = "Invalid email or password." };
        }

        if (!user.IsActive)
        {
            return new AuthResponseDTO { Success = false, Error = "Your account is deactivated. Please contact an administrator." };
        }

        var validPassword = _userManager.CheckPasswordAsync(user, request.Password).GetAwaiter().GetResult();
        if (!validPassword)
        {
            return new AuthResponseDTO { Success = false, Error = "Invalid email or password." };
        }

        var roles = _userManager.GetRolesAsync(user).GetAwaiter().GetResult();
        var role = roles.FirstOrDefault() ?? UserRoles.Applicant;

        _auditLogService.Log(user.Id, "Login", "ApplicationUser", user.Id, $"User {user.Email} logged in ({role})");
        return BuildAuthResponse(user, role);
    }

    public AuthResponseDTO Register(RegisterRequestDTO request)
    {
        var email = request.Email.Trim();
        var existing = _userManager.FindByEmailAsync(email).GetAwaiter().GetResult();
        if (existing != null)
        {
            return new AuthResponseDTO { Success = false, Error = "An account with this email already exists." };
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

        var createResult = _userManager.CreateAsync(user, request.Password).GetAwaiter().GetResult();
        if (!createResult.Succeeded)
        {
            return new AuthResponseDTO
            {
                Success = false,
                Error = string.Join("; ", createResult.Errors.Select(e => e.Description))
            };
        }

        _userManager.AddToRoleAsync(user, UserRoles.Applicant).GetAwaiter().GetResult();
        _auditLogService.Log(user.Id, "Register", "ApplicationUser", user.Id, $"New applicant registered: {user.Email}");

        return BuildAuthResponse(user, UserRoles.Applicant);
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
            Success = true,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = role,
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAt = expiresAt
        };
    }
}
