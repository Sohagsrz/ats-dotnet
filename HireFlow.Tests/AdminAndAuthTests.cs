using AutoMapper;
using HireFlow.BLL.Mapping;
using HireFlow.BLL.Repository.Admin;
using HireFlow.BLL.Repository.AI;
using HireFlow.Common.Configuration;
using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace HireFlow.Tests;

public class AdminAndAuthTests
{
    private static AppDbContext CreateInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new AppDbContext(options);
    }

    private static UserManager<ApplicationUser> CreateNullUserManager()
    {
        var store = new TestUserStore();
        return new UserManager<ApplicationUser>(
            store,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            new LoggerFactory().CreateLogger<UserManager<ApplicationUser>>());
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<AdminMappingProfile>(), new LoggerFactory());
        return config.CreateMapper();
    }

    [Fact]
    public void AuditLogService_LogsAndReturnsRecentEntries()
    {
        using var db = CreateInMemoryDb(nameof(AuditLogService_LogsAndReturnsRecentEntries));
        var service = new AuditLogService(db, CreateMapper());

        service.Log("admin-1", "CreateDepartment", "Department", "10", "Created Engineering");
        var logs = service.GetRecent(10);

        Assert.Single(logs);
        Assert.Equal("CreateDepartment", logs[0].Action);
        Assert.Equal("Department", logs[0].EntityName);
        Assert.Equal("10", logs[0].EntityId);
    }

    [Fact]
    public void AdminService_DepartmentAndSkillCrud_WorksAndLogs()
    {
        using var db = CreateInMemoryDb(nameof(AdminService_DepartmentAndSkillCrud_WorksAndLogs));
        var mapper = CreateMapper();
        var audit = new AuditLogService(db, mapper);
        var admin = new AdminService(db, CreateNullUserManager(), audit, mapper);

        var dept = admin.CreateDepartment(new DepartmentUpsertDTO { Name = "Security", Description = "AppSec" }, "admin-1");
        Assert.Equal("Security", dept.Name);

        var updatedDept = admin.UpdateDepartment(dept.Id, new DepartmentUpsertDTO { Name = "Cybersecurity", Description = "InfoSec" }, "admin-1");
        Assert.True(updatedDept);

        var skill = admin.CreateSkill(new SkillUpsertDTO { Name = "GraphQL", Category = "API" }, "admin-1");
        Assert.Equal("GraphQL", skill.Name);

        var departments = admin.GetDepartments();
        var skills = admin.GetSkills();
        Assert.Single(departments);
        Assert.Equal("Cybersecurity", departments[0].Name);
        Assert.Single(skills);

        Assert.True(admin.DeleteDepartment(dept.Id, "admin-1"));
        Assert.True(admin.DeleteSkill(skill.Id, "admin-1"));
        Assert.Empty(admin.GetDepartments());
        Assert.Empty(admin.GetSkills());
    }

    [Fact]
    public void AdminService_AnalyticsAndCsvExport_ComputesMetricsCorrectly()
    {
        using var db = CreateInMemoryDb(nameof(AdminService_AnalyticsAndCsvExport_ComputesMetricsCorrectly));
        db.Users.Add(new ApplicationUser { Id = "u1", Email = "a@b.com", FullName = "A", IsActive = true });
        db.JobPostings.Add(new JobPosting
        {
            Id = 1,
            Title = "Backend Engineer",
            Description = "ASP.NET",
            Location = "Dhaka",
            DepartmentId = 1,
            Status = (int)JobStatus.Active
        });
        db.JobApplications.AddRange(
            new JobApplication { Id = 1, JobPostingId = 1, CandidateProfileId = 1, CurrentStage = ApplicationStage.Applied },
            new JobApplication { Id = 2, JobPostingId = 1, CandidateProfileId = 2, CurrentStage = ApplicationStage.Shortlisted },
            new JobApplication { Id = 3, JobPostingId = 1, CandidateProfileId = 3, CurrentStage = ApplicationStage.Hired }
        );
        db.SaveChanges();

        var mapper = CreateMapper();
        var admin = new AdminService(db, CreateNullUserManager(), new AuditLogService(db, mapper), mapper);
        var analytics = admin.GetAnalytics();

        Assert.Equal(1, analytics.TotalJobs);
        Assert.Equal(1, analytics.OpenJobs);
        Assert.Equal(3, analytics.TotalApplications);
        Assert.Equal(2, analytics.ShortlistedCount);
        Assert.Equal(1, analytics.HiredCount);
        Assert.Equal(66.7, analytics.ShortlistRate);

        var csv = admin.ExportHiringReportCsv();
        Assert.Contains("Backend Engineer", csv);
        Assert.Contains("JobId,Title,DepartmentId", csv);
    }

    [Fact]
    public void AIService_ReturnsHelpfulError_WhenApiKeyIsMissing()
    {
        var ai = new AIService(new HttpClient(), new GeminiSettings { ApiKey = "" });
        var result = ai.GenerateText(new AIRequestDTO { Prompt = "Hello" });

        Assert.False(result.Success);
        Assert.Contains("ApiKey", result.Error);
    }

    [Fact]
    public void AdminService_SystemSettings_UpsertAndDelete_Works()
    {
        using var db = CreateInMemoryDb(nameof(AdminService_SystemSettings_UpsertAndDelete_Works));
        var mapper = CreateMapper();
        var admin = new AdminService(db, CreateNullUserManager(), new AuditLogService(db, mapper), mapper);

        var created = admin.UpsertSetting(new SystemSettingUpsertDTO
        {
            Key = "MaxResumeSizeMb",
            Value = "5",
            Description = "Max upload size"
        }, "admin-1");
        Assert.Equal("5", created.Value);

        var updated = admin.UpsertSetting(new SystemSettingUpsertDTO
        {
            Key = "MaxResumeSizeMb",
            Value = "10"
        }, "admin-1");
        Assert.Equal("10", updated.Value);

        var all = admin.GetSettings();
        Assert.Single(all);
        Assert.True(admin.DeleteSetting(created.Id, "admin-1"));
        Assert.Empty(admin.GetSettings());
    }

    private sealed class TestUserStore : IUserStore<ApplicationUser>
    {
        public void Dispose() { }
        public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.Id);
        public Task<string?> GetUserNameAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.UserName);
        public Task SetUserNameAsync(ApplicationUser user, string? userName, CancellationToken cancellationToken) { user.UserName = userName; return Task.CompletedTask; }
        public Task<string?> GetNormalizedUserNameAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(user.NormalizedUserName);
        public Task SetNormalizedUserNameAsync(ApplicationUser user, string? normalizedName, CancellationToken cancellationToken) { user.NormalizedUserName = normalizedName; return Task.CompletedTask; }
        public Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken) => Task.FromResult(IdentityResult.Success);
        public Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken) => Task.FromResult<ApplicationUser?>(null);
        public Task<ApplicationUser?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken) => Task.FromResult<ApplicationUser?>(null);
    }
}
