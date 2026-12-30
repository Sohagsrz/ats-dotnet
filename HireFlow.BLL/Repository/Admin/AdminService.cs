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

    public List<UserSummaryDTO> GetUsers()
    {
        var users = _userManager.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .ToList();

        var result = new List<UserSummaryDTO>(users.Count);
        foreach (var user in users)
        {
            var roles = _userManager.GetRolesAsync(user).GetAwaiter().GetResult();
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

    public UserSummaryDTO CreateUser(CreateUserRequestDTO request, string actorUserId)
    {
        if (!UserRoles.All.Contains(request.Role))
        {
            return new UserSummaryDTO { Error = $"Invalid role '{request.Role}'." };
        }

        var email = request.Email.Trim();
        if (_userManager.FindByEmailAsync(email).GetAwaiter().GetResult() != null)
        {
            return new UserSummaryDTO { Error = "A user with this email already exists." };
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
            return new UserSummaryDTO { Error = string.Join("; ", createResult.Errors.Select(e => e.Description)) };
        }

        _userManager.AddToRoleAsync(user, request.Role).GetAwaiter().GetResult();
        _auditLogService.Log(actorUserId, "CreateUser", "ApplicationUser", user.Id, $"Created {request.Role} account for {user.Email}");

        return new UserSummaryDTO
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = request.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    public bool ToggleUserActive(string targetUserId, string actorUserId)
    {
        var user = _userManager.FindByIdAsync(targetUserId).GetAwaiter().GetResult();
        if (user == null || user.Id == actorUserId)
        {
            return false;
        }

        user.IsActive = !user.IsActive;
        _userManager.UpdateAsync(user).GetAwaiter().GetResult();
        _auditLogService.Log(
            actorUserId,
            user.IsActive ? "ActivateUser" : "DeactivateUser",
            "ApplicationUser",
            user.Id,
            $"{(user.IsActive ? "Activated" : "Deactivated")} {user.Email}");

        return true;
    }

    public bool UpdateUserRole(string targetUserId, string role, string actorUserId)
    {
        if (!UserRoles.All.Contains(role))
        {
            return false;
        }

        var user = _userManager.FindByIdAsync(targetUserId).GetAwaiter().GetResult();
        if (user == null)
        {
            return false;
        }

        var existingRoles = _userManager.GetRolesAsync(user).GetAwaiter().GetResult();
        if (existingRoles.Count > 0)
        {
            _userManager.RemoveFromRolesAsync(user, existingRoles).GetAwaiter().GetResult();
        }

        _userManager.AddToRoleAsync(user, role).GetAwaiter().GetResult();
        _auditLogService.Log(actorUserId, "UpdateRole", "ApplicationUser", user.Id, $"Changed role for {user.Email} to {role}");
        return true;
    }

    public List<DepartmentDTO> GetDepartments()
    {
        return _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                CreatedAt = d.CreatedAt
            })
            .ToList();
    }

    public DepartmentDTO? GetDepartmentById(int id)
    {
        return _db.Departments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                CreatedAt = d.CreatedAt
            })
            .FirstOrDefault();
    }

    public DepartmentDTO CreateDepartment(DepartmentUpsertDTO dto, string actorUserId)
    {
        var entity = new Department
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _db.Departments.Add(entity);
        _db.SaveChanges();
        _auditLogService.Log(actorUserId, "CreateDepartment", "Department", entity.Id.ToString(), $"Created department {entity.Name}");

        return new DepartmentDTO
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt
        };
    }

    public bool UpdateDepartment(int id, DepartmentUpsertDTO dto, string actorUserId)
    {
        var entity = _db.Departments.Find(id);
        if (entity == null) return false;

        entity.Name = dto.Name.Trim();
        entity.Description = dto.Description?.Trim();
        _db.SaveChanges();
        _auditLogService.Log(actorUserId, "UpdateDepartment", "Department", id.ToString(), $"Updated department {entity.Name}");
        return true;
    }

    public bool DeleteDepartment(int id, string actorUserId)
    {
        var entity = _db.Departments.Find(id);
        if (entity == null) return false;

        _db.Departments.Remove(entity);
        _db.SaveChanges();
        _auditLogService.Log(actorUserId, "DeleteDepartment", "Department", id.ToString(), $"Deleted department {entity.Name}");
        return true;
    }

    public List<SkillDTO> GetSkills()
    {
        return _db.Skills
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
            .ToList();
    }

    public SkillDTO? GetSkillById(int id)
    {
        return _db.Skills
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SkillDTO
            {
                Id = s.Id,
                Name = s.Name,
                Category = s.Category,
                CreatedAt = s.CreatedAt
            })
            .FirstOrDefault();
    }

    public SkillDTO CreateSkill(SkillUpsertDTO dto, string actorUserId)
    {
        var entity = new Skill
        {
            Name = dto.Name.Trim(),
            Category = dto.Category.Trim(),
            CreatedAt = DateTime.UtcNow
        };
        _db.Skills.Add(entity);
        _db.SaveChanges();
        _auditLogService.Log(actorUserId, "CreateSkill", "Skill", entity.Id.ToString(), $"Created skill {entity.Name} ({entity.Category})");

        return new SkillDTO
        {
            Id = entity.Id,
            Name = entity.Name,
            Category = entity.Category,
            CreatedAt = entity.CreatedAt
        };
    }

    public bool UpdateSkill(int id, SkillUpsertDTO dto, string actorUserId)
    {
        var entity = _db.Skills.Find(id);
        if (entity == null) return false;

        entity.Name = dto.Name.Trim();
        entity.Category = dto.Category.Trim();
        _db.SaveChanges();
        _auditLogService.Log(actorUserId, "UpdateSkill", "Skill", id.ToString(), $"Updated skill {entity.Name}");
        return true;
    }

    public bool DeleteSkill(int id, string actorUserId)
    {
        var entity = _db.Skills.Find(id);
        if (entity == null) return false;

        _db.Skills.Remove(entity);
        _db.SaveChanges();
        _auditLogService.Log(actorUserId, "DeleteSkill", "Skill", id.ToString(), $"Deleted skill {entity.Name}");
        return true;
    }

    public AdminAnalyticsDTO GetAnalytics()
    {
        var totalUsers = _db.Users.Count();
        var activeUsers = _db.Users.Count(u => u.IsActive);
        var totalJobs = _db.JobPostings.Count();
        var openJobs = _db.JobPostings.Count(j => j.Status == (int)JobStatus.Active);

        var applications = _db.JobApplications
            .AsNoTracking()
            .Select(a => a.CurrentStage)
            .ToList();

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

    public string ExportHiringReportCsv()
    {
        var rows = _db.JobPostings
            .AsNoTracking()
            .Include(j => j.Applications)
            .OrderByDescending(j => j.CreatedAt)
            .ToList();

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

    public List<SystemSettingDTO> GetSettings()
    {
        return _db.SystemSettings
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
            .ToList();
    }

    public SystemSettingDTO UpsertSetting(SystemSettingUpsertDTO dto, string actorUserId)
    {
        var key = dto.Key.Trim();
        var existing = _db.SystemSettings.FirstOrDefault(s => s.Key == key);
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
            _db.SaveChanges();
            _auditLogService.Log(actorUserId, "CreateSetting", "SystemSetting", existing.Id.ToString(), $"Created setting {existing.Key}={existing.Value}");
        }
        else
        {
            existing.Value = dto.Value.Trim();
            if (dto.Description != null)
            {
                existing.Description = dto.Description.Trim();
            }
            existing.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            _auditLogService.Log(actorUserId, "UpdateSetting", "SystemSetting", existing.Id.ToString(), $"Updated setting {existing.Key}={existing.Value}");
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

    public bool DeleteSetting(int id, string actorUserId)
    {
        var entity = _db.SystemSettings.Find(id);
        if (entity == null) return false;

        _db.SystemSettings.Remove(entity);
        _db.SaveChanges();
        _auditLogService.Log(actorUserId, "DeleteSetting", "SystemSetting", id.ToString(), $"Deleted setting {entity.Key}");
        return true;
    }
}
