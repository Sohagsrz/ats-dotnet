using HireFlow.BLL.Repositories;
using HireFlow.DAL.EF;
using HireFlow.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HireFlow.Tests;

public class RecruiterServiceTests
{
    private static HireFlowDbContext CreateTestContext()
    {
        var dbName = $"AtsRecruter_UnitTest_{Guid.NewGuid():N}";
        var options = new DbContextOptionsBuilder<HireFlowDbContext>()
            .UseSqlServer($"Data Source=LAPTOP-TPKJGGSO\\SQLEXPRESS;Initial Catalog={dbName};TrustServerCertificate=True;Integrated Security=True;")
            .Options;

        var ctx = new HireFlowDbContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    [Fact]
    public void JobService_AddCloseArchiveDelete_Works()
    {
        using var ctx = CreateTestContext();
        try
        {
            IJobService jobService = new JobService(ctx);

            var job = new JobPosting
            {
                Title = "Senior .NET Developer",
                Description = "Build Web APIs",
                Requirements = "C#, .NET, SQL Server",
                DepartmentId = 1,
                RecruiterId = 1,
                HiringManagerId = 2,
                Location = "Dhaka",
                JobType = 0,
                Status = 1
            };

            jobService.AddJob(job, new List<int> { 1, 2, 3 });
            Assert.True(job.Id > 0);
            Assert.Equal(3, jobService.GetById(job.Id)!.RequiredSkills.Count);

            jobService.CloseJob(job.Id);
            Assert.Equal(2, jobService.GetById(job.Id)!.Status);

            jobService.ArchiveJob(job.Id);
            Assert.Equal(3, jobService.GetById(job.Id)!.Status);

            jobService.DeleteJob(job.Id);
            Assert.Null(jobService.GetById(job.Id));
        }
        finally
        {
            ctx.Database.EnsureDeleted();
        }
    }

    [Fact]
    public void PipelineService_AddApplicantAndMoveStage_WorksWithAIMatch()
    {
        using var ctx = CreateTestContext();
        try
        {
            IJobService jobService = new JobService(ctx);
            IPipelineService pipeline = new PipelineService(ctx);

            var job = new JobPosting
            {
                Title = "Backend Engineer",
                Description = "API work",
                Location = "Remote",
                DepartmentId = 1
            };
            jobService.AddJob(job, new List<int> { 1, 2 });

            var app = new JobApplication
            {
                JobPostingId = job.Id,
                ApplicantName = "Ayesha",
                ApplicantEmail = "ayesha@example.com",
                ResumeText = "4 years experience in C# and .NET"
            };
            pipeline.AddApplicant(app);

            Assert.True(app.Id > 0);
            Assert.Equal(100, app.MatchPercentage);
            Assert.Equal(4, app.ExperienceYears);
            Assert.Equal(0, app.Stage);

            pipeline.UpdateStage(app.Id, 2, "Great fit");
            var updated = pipeline.GetApplicantById(app.Id)!;
            Assert.Equal(2, updated.Stage);
            Assert.Equal("Great fit", updated.ScreeningNotes);
        }
        finally
        {
            ctx.Database.EnsureDeleted();
        }
    }
}
