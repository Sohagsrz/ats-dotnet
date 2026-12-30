using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace HireFlow.BLL.Repository.Admin;

public class AdminService : IAdminService
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IAuditLogService _auditLogService;

    public AdminService(
        AppDbContext db,
        UserManager<ApplicationUser> userManager,
        IAuditLogService auditLogService)
    {
        _db = db;
        _userManager = userManager;
        _auditLogService = auditLogService;
    }

    public async Task<List<UserSummaryDTO>> GetUsersAsync()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        var result = new List<UserSummaryDTO>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new UserSummaryDTO
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? UserRoles.Applicant,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            });
        }

        return result;
    }

    public async Task<(bool Success, UserSummaryDTO? User, string? Error)> CreateUserAsync(CreateUserRequestDTO request, string actorUserId)
    {
        if (!UserRoles.All.Contains(request.Role))
        {
            return (false, null, $"Invalid role '{request.Role}'.");
        }

        var email = request.Email.Trim();
        if (await _userManager.FindByEmailAsync(email) != null)
        {
            return (false, null, "A user with this email already exists.");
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
            return (false, null, string.Join("; ", createResult.Errors.Select(e => e.Description)));
        }

        await _userManager.AddToRoleAsync(user, request.Role);
        await _auditLogService.LogAsync(actorUserId, "CreateUser", "ApplicationUser", user.Id, $"Created {request.Role} account for {user.Email}");

        return (true, new UserSummaryDTO
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = request.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        }, null);
    }

    public async Task<(bool Success, string? Error)> ToggleUserActiveAsync(string targetUserId, string actorUserId)
    {
        var user = await _userManager.FindByIdAsync(targetUserId);
        if (user == null)
        {
            return (false, "User not found.");
        }

        if (user.Id == actorUserId)
        {
            return (false, "You cannot deactivate your own admin account.");
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);
        await _auditLogService.LogAsync(
            actorUserId,
            user.IsActive ? "ActivateUser" : "DeactivateUser",
            "ApplicationUser",
            user.Id,
            $"{(user.IsActive ? "Activated" : "Deactivated")} {user.Email}");

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateUserRoleAsync(string targetUserId, string role, string actorUserId)
    {
        if (!UserRoles.All.Contains(role))
        {
            return (false, $"Invalid role '{role}'.");
        }

        var user = await _userManager.FindByIdAsync(targetUserId);
        if (user == null)
        {
            return (false, "User not found.");
        }

        var existingRoles = await _userManager.GetRolesAsync(user);
        if (existingRoles.Count > 0)
        {
            await _userManager.RemoveFromRolesAsync(user, existingRoles);
        }

        await _userManager.AddToRoleAsync(user, role);
        await _auditLogService.LogAsync(actorUserId, "UpdateRole", "ApplicationUser", user.Id, $"Changed role for {user.Email} to {role}");
        return (true, null);
    }

    public async Task<List<DepartmentDTO>> GetDepartmentsAsync()
    {
        return await _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                CreatedAt = d.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<DepartmentDTO?> GetDepartmentByIdAsync(int id)
    {
        return await _db.Departments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                CreatedAt = d.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DepartmentDTO> CreateDepartmentAsync(DepartmentUpsertDTO dto, string actorUserId)
    {
        var entity = new Department
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _db.Departments.Add(entity);
        await _db.SaveChangesAsync();
        await _auditLogService.LogAsync(actorUserId, "CreateDepartment", "Department", entity.Id.ToString(), $"Created department {entity.Name}");

        return new DepartmentDTO
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<bool> UpdateDepartmentAsync(int id, DepartmentUpsertDTO dto, string actorUserId)
    {
        var entity = await _db.Departments.FindAsync(id);
        if (entity == null) return false;

        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description?.Trim();
        await _db.SaveChangesAsync();
        await _auditLogService.LogAsync(actorUserId, "UpdateDepartment", "Department", id.ToString(), $"Updated department {entity.Name}");
        return true;
    }

    public async Task<bool> DeleteDepartmentAsync(int id, string actorUserId)
    {
        var entity = await _db.Departments.FindAsync(id);
        if (entity == null) return false;

        _db.Departments.Remove(entity);
        await _db.SaveChangesAsync();
        await _auditLogService.LogAsync(actorUserId, "DeleteDepartment", "Department", id.ToString(), $"Deleted department {entity.Name}");
        return true;
    }

    public async Task<List<SkillDTO>> GetSkillsAsync()
    {
        return await _db.Skills
            .AsNoTracking()
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Name)
            .Select(s => new SkillDTO
            {
                Id = s.Id,
                Name = s.Name,
                Category = s.Category,
                CreatedAt = s.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<SkillDTO?> GetSkillByIdAsync(int id)
    {
        return await _db.Skills
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SkillDTO
            {
                Id = s.Id,
                Name = s.Name,
                Category = s.Category,
                CreatedAt = s.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<SkillDTO> CreateSkillAsync(SkillUpsertDTO dto, string actorUserId)
    {
        var entity = new Skill
        {
            Name = dto.Name.Trim(),
            Category = dto.Category.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _db.Skills.Add(entity);
        await _db.SaveChangesAsync();
        await _auditLogService.LogAsync(actorUserId, "CreateSkill", "Skill", entity.Id.ToString(), $"Created skill {entity.Name} ({entity.Category})");

        return new SkillDTO
        {
            Id = entity.Id,
            Name = entity.Name,
            Category = entity.Category,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<bool> UpdateSkillAsync(int id, SkillUpsertDTO dto, string actorUserId)
    {
        var entity = await _db.Skills.FindAsync(id);
        if (entity == null) return false;

        entity.Name = dto.Name.Trim();
        entity.Category = dto.Category.Trim();
        await _db.SaveChangesAsync();
        await _auditLogService.LogAsync(actorUserId, "UpdateSkill", "Skill", id.ToString(), $"Updated skill {entity.Name}");
        return true;
    }

    public async Task<bool> DeleteSkillAsync(int id, string actorUserId)
    {
        var entity = await _db.Skills.FindAsync(id);
        if (entity == null) return false;

        _db.Skills.Remove(entity);
        await _db.SaveChangesAsync();
        await _auditLogService.LogAsync(actorUserId, "DeleteSkill", "Skill", id.ToString(), $"Deleted skill {entity.Name}");
        return true;
    }

    public async Task<AdminAnalyticsDTO> GetAnalyticsAsync()
    {
        var totalUsers = await _db.Users.CountAsync();
        var activeUsers = await _db.Users.CountAsync(u => u.IsActive);
        var totalJobs = await _db.JobPostings.CountAsync();
        var openJobs = await _db.JobPostings.CountAsync(j => j.Status == (int)JobStatus.Active);

        var applications = await _db.JobApplications
            .AsNoTracking()
            .Select(a => a.CurrentStage)
            .ToListAsync();

        var totalApplications = applications.Count;
        var shortlistedCount = applications.Count(s => s.HasValue && s.Value >= ApplicationStage.Shortlisted && s.Value != ApplicationStage.Rejected);
        var hiredCount = applications.Count(s => s == ApplicationStage.Hired);
        var shortlistRate = totalApplications > 0
            ? Math.Round((double)shortlistedCount / totalApplications * 100, 1)
            : 0.0;

        var funnel = Enum.GetValues<ApplicationStage>()
            .Select(stage => new PipelineStageCountDTO
            {
                Stage = stage.ToString(),
                Count = applications.Count(s => s == stage)
            })
            .ToList();

        return new AdminAnalyticsDTO
        {
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            TotalJobs = totalJobs,
            OpenJobs = openJobs,
            TotalApplications = totalApplications,
            ShortlistedCount = shortlistedCount,
            HiredCount = hiredCount,
            ShortlistRate = shortlistRate,
            PipelineFunnel = funnel
        };
    }

    public async Task<string> ExportHiringReportCsvAsync()
    {
        var rows = await _db.JobPostings
            .AsNoTracking()
            .Include(j => j.Applications)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("JobId,Title,DepartmentId,Location,Status,TotalApplications,Shortlisted,Hired,CreatedAt");

        foreach (var job in rows)
        {
            var title = $"\"{job.Title.Replace("\"", "\"\"")}\"";
            var location = $"\"{job.Location.Replace("\"", "\"\"")}\"";
            var statusName = Enum.IsDefined(typeof(JobStatus), job.Status)
                ? ((JobStatus)job.Status).ToString()
                : job.Status.ToString();
            var totalApps = job.Applications.Count;
            var shortlisted = job.Applications.Count(a => a.CurrentStage.HasValue && a.CurrentStage.Value >= ApplicationStage.Shortlisted && a.CurrentStage.Value != ApplicationStage.Rejected);
            var hired = job.Applications.Count(a => a.CurrentStage == ApplicationStage.Hired);

            sb.AppendLine($"{job.Id},{title},{job.DepartmentId},{location},{statusName},{totalApps},{shortlisted},{hired},{job.CreatedAt:O}");
        }

        return sb.ToString();
    }

    public async Task<List<SystemSettingDTO>> GetSettingsAsync()
    {
        return await _db.SystemSettings
            .AsNoTracking()
            .OrderBy(s => s.Key)
            .Select(s => new SystemSettingDTO
            {
                Id = s.Id,
                Key = s.Key,
                Value = s.Value,
                Description = s.Description,
                UpdatedAt = s.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<SystemSettingDTO> UpsertSettingAsync(SystemSettingUpsertDTO dto, string actorUserId)
    {
        var key = dto.Key.Trim();
        var existing = await _db.SystemSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (existing == null)
        {
            existing = new SystemSetting
            {
                Key = key,
                Value = dto.Value.Trim(),
                Description = dto.Description?.Trim(),
                UpdatedAt = DateTime.UtcNow
            };
            _db.SystemSettings.Add(existing);
            await _db.SaveChangesAsync();
            await _auditLogService.LogAsync(actorUserId, "CreateSetting", "SystemSetting", existing.Id.ToString(), $"Created setting {existing.Key}={existing.Value}");
        }
        else
        {
            existing.Value = dto.Value.Trim();
            if (dto.Description != null)
            {
                existing.Description = dto.Description.Trim();
            }
            existing.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            await _auditLogService.LogAsync(actorUserId, "UpdateSetting", "SystemSetting", existing.Id.ToString(), $"Updated setting {existing.Key}={existing.Value}");
        }

        return new SystemSettingDTO
        {
            Id = existing.Id,
            Key = existing.Key,
            Value = existing.Value,
            Description = existing.Description,
            UpdatedAt = existing.UpdatedAt
        };
    }

    public async Task<bool> DeleteSettingAsync(int id, string actorUserId)
    {
        var entity = await _db.SystemSettings.FindAsync(id);
        if (entity == null) return false;

        _db.SystemSettings.Remove(entity);
        await _db.SaveChangesAsync();
        await _auditLogService.LogAsync(actorUserId, "DeleteSetting", "SystemSetting", id.ToString(), $"Deleted setting {entity.Key}");
        return true;
    }
}
