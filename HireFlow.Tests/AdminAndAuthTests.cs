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

    [Fact]
    public async Task AuditLogService_LogsAndReturnsRecentEntries()
    {
        await using var db = CreateInMemoryDb(nameof(AuditLogService_LogsAndReturnsRecentEntries));
        var service = new AuditLogService(db);

        await service.LogAsync("admin-1", "CreateDepartment", "Department", "10", "Created Engineering");
        var logs = await service.GetRecentAsync(10);

        Assert.Single(logs);
        Assert.Equal("CreateDepartment", logs[0].Action);
        Assert.Equal("Department", logs[0].EntityName);
        Assert.Equal("10", logs[0].EntityId);
    }

    [Fact]
    public async Task AdminService_DepartmentAndSkillCrud_WorksAndLogs()
    {
        await using var db = CreateInMemoryDb(nameof(AdminService_DepartmentAndSkillCrud_WorksAndLogs));
        var audit = new AuditLogService(db);
        var admin = new AdminService(db, CreateNullUserManager(), audit);

        var dept = await admin.CreateDepartmentAsync(new DepartmentUpsertDTO { Name = "Security", Description = "AppSec" }, "admin-1");
        Assert.Equal("Security", dept.Name);

        var updatedDept = await admin.UpdateDepartmentAsync(dept.Id, new DepartmentUpsertDTO { Name = "Cybersecurity", Description = "InfoSec" }, "admin-1");
        Assert.True(updatedDept);

        var skill = await admin.CreateSkillAsync(new SkillUpsertDTO { Name = "GraphQL", Category = "API" }, "admin-1");
        Assert.Equal("GraphQL", skill.Name);

        var departments = await admin.GetDepartmentsAsync();
        var skills = await admin.GetSkillsAsync();
        Assert.Single(departments);
        Assert.Equal("Cybersecurity", departments[0].Name);
        Assert.Single(skills);

        Assert.True(await admin.DeleteDepartmentAsync(dept.Id, "admin-1"));
        Assert.True(await admin.DeleteSkillAsync(skill.Id, "admin-1"));
        Assert.Empty(await admin.GetDepartmentsAsync());
        Assert.Empty(await admin.GetSkillsAsync());
    }

    [Fact]
    public async Task AdminService_AnalyticsAndCsvExport_ComputesMetricsCorrectly()
    {
        await using var db = CreateInMemoryDb(nameof(AdminService_AnalyticsAndCsvExport_ComputesMetricsCorrectly));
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
        await db.SaveChangesAsync();

        var admin = new AdminService(db, CreateNullUserManager(), new AuditLogService(db));
        var analytics = await admin.GetAnalyticsAsync();

        Assert.Equal(1, analytics.TotalJobs);
        Assert.Equal(1, analytics.OpenJobs);
        Assert.Equal(3, analytics.TotalApplications);
        Assert.Equal(2, analytics.ShortlistedCount);
        Assert.Equal(1, analytics.HiredCount);
        Assert.Equal(66.7, analytics.ShortlistRate);

        var csv = await admin.ExportHiringReportCsvAsync();
        Assert.Contains("Backend Engineer", csv);
        Assert.Contains("JobId,Title,DepartmentId", csv);
    }

    [Fact]
    public async Task AIService_ReturnsHelpfulError_WhenApiKeyIsMissing()
    {
        var ai = new AIService(new HttpClient(), new GeminiSettings { ApiKey = "" });
        var result = await ai.GenerateTextAsync(new AIRequestDTO { Prompt = "Hello" });

        Assert.False(result.Success);
        Assert.Contains("ApiKey", result.Error);
    }

    [Fact]
    public async Task AdminService_SystemSettings_UpsertAndDelete_Works()
    {
        await using var db = CreateInMemoryDb(nameof(AdminService_SystemSettings_UpsertAndDelete_Works));
        var admin = new AdminService(db, CreateNullUserManager(), new AuditLogService(db));

        var created = await admin.UpsertSettingAsync(new SystemSettingUpsertDTO
        {
            Key = "MaxResumeSizeMb",
            Value = "5",
            Description = "Max upload size"
        }, "admin-1");
        Assert.Equal("5", created.Value);

        var updated = await admin.UpsertSettingAsync(new SystemSettingUpsertDTO
        {
            Key = "MaxResumeSizeMb",
            Value = "10"
        }, "admin-1");
        Assert.Equal("10", updated.Value);

        var all = await admin.GetSettingsAsync();
        Assert.Single(all);
        Assert.True(await admin.DeleteSettingAsync(created.Id, "admin-1"));
        Assert.Empty(await admin.GetSettingsAsync());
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
