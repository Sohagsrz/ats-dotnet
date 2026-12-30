using AutoMapper;
using HireFlow.BLL.Mapping;
using HireFlow.BLL.Repository.JobBoard;
using HireFlow.BLL.Repository.Notification;
using HireFlow.BLL.Repository.Recruiter;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using Xunit;

namespace HireFlow.Tests
{
    public class RecruiterServiceTests
    {
        private static AppDbContext CreateTestContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase($"HireFlow_Test_{Guid.NewGuid():N}")
                .Options;

            var ctx = new AppDbContext(options);
            ctx.Database.EnsureCreated();
            return ctx;
        }

        private static IMapper CreateMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<NotificationMappingProfile>();
                cfg.AddProfile<RecruiterMappingProfile>();
            }, NullLoggerFactory.Instance);
            return config.CreateMapper();
        }

        [Fact]
        public void JobService_AddUpdateCloseArchiveDelete_Works()
        {
            using var ctx = CreateTestContext();
            IJobService jobService = new JobService(ctx);

            var job = new JobPosting
            {
                Title = "Senior .NET Developer",
                Description = "Build Web APIs",
                Requirements = "C#, ASP.NET Core, SQL Server",
                DepartmentId = 1,
                RecruiterId = 1,
                HiringManagerId = 2,
                Location = "Dhaka",
                JobType = (int)JobType.FullTime,
                Status = (int)JobStatus.Active
            };

            jobService.AddJob(job, new List<int> { 1, 2, 3 });
            Assert.True(job.Id > 0);
            Assert.Equal(3, jobService.GetById(job.Id)!.RequiredSkills.Count);

            job.Title = "Lead .NET Developer";
            jobService.UpdateJob(job.Id, job, new List<int> { 1, 2 });
            var updated = jobService.GetById(job.Id)!;
            Assert.Equal("Lead .NET Developer", updated.Title);
            Assert.Equal(2, updated.RequiredSkills.Count);

            jobService.CloseJob(job.Id);
            Assert.Equal((int)JobStatus.Closed, jobService.GetById(job.Id)!.Status);

            jobService.ArchiveJob(job.Id);
            Assert.Equal((int)JobStatus.Archived, jobService.GetById(job.Id)!.Status);

            jobService.DeleteJob(job.Id);
            Assert.Null(jobService.GetById(job.Id));
        }

        [Fact]
        public void JobBoardService_ReadsRealJobPostingsAndHidesClosedJobs()
        {
            using var ctx = CreateTestContext();
            IJobService jobService = new JobService(ctx);
            IJobBoardService jobBoard = new JobBoardService(ctx);

            var activeBefore = jobBoard.Browse(null, null, null, null, null);
            Assert.Equal(4, activeBefore.Count);

            jobService.CloseJob(4);
            var activeAfter = jobBoard.Browse(null, null, null, null, null);
            Assert.Equal(3, activeAfter.Count);
            Assert.DoesNotContain(activeAfter, j => j.Id == 4);

            var gap = jobBoard.GetSkillGap(1, "seed-candidate-1");
            Assert.NotNull(gap);
            Assert.True(gap!.HasCandidateProfile);
            Assert.Equal(100, gap.MatchPercentage);
        }

        [Fact]
        public void PipelineService_ExcludesDrafts_ScoresMatch_AndCreatesNotificationOnStageUpdate()
        {
            using var ctx = CreateTestContext();
            INotificationService notificationService = new NotificationService(ctx, CreateMapper());
            IPipelineService pipeline = new PipelineService(ctx, notificationService);

            var dashboard = pipeline.GetDashboard();
            Assert.Equal(4, dashboard.ActiveJobsCount);
            Assert.Equal(1, dashboard.NewApplicationsCount);
            Assert.Equal(1, dashboard.ShortlistedCount);

            // Job #2 has only a Draft seeded application (must be excluded)
            var job2Apps = pipeline.GetApplicantsForJob(2);
            Assert.Empty(job2Apps);

            // Job #1 has 2 sent applications (seed-candidate-1 and seed-candidate-3)
            var job1Apps = pipeline.GetApplicantsForJob(1);
            Assert.Equal(2, job1Apps.Count);

            var tanvirApp = job1Apps.Find(a => a.ApplicantEmail == "tanvir.ahmed@example.com.bd");
            Assert.NotNull(tanvirApp);
            Assert.Equal(100, tanvirApp!.MatchPercentage);

            var refreshed = pipeline.AnalyzeWithAI(tanvirApp.Id);
            Assert.NotNull(refreshed);
            Assert.Equal(100, refreshed!.MatchPercentage);

            var beforeNotifCount = notificationService.GetAllByUserId(tanvirApp.UserId).Count;
            var ok = pipeline.UpdateStage(tanvirApp.Id, ApplicationStage.InterviewScheduled, "Technical round set");
            Assert.True(ok);

            var afterApp = pipeline.GetApplicantById(tanvirApp.Id)!;
            Assert.Equal(ApplicationStage.InterviewScheduled, afterApp.Stage);
            Assert.Equal("Technical round set", afterApp.ScreeningNotes);

            var afterNotifCount = notificationService.GetAllByUserId(tanvirApp.UserId).Count;
            Assert.Equal(beforeNotifCount + 1, afterNotifCount);
        }

        [Fact]
        public void SkillCatalog_Has200PlusSkills_AcrossAllCategories_AndPreservesSeededIds()
        {
            var skills = SkillCatalog.GetAll();
            Assert.True(skills.Count >= 200, $"Expected 200+ skills, found {skills.Count}.");

            Assert.Contains(skills, s => s.Category == "Programming");
            Assert.Contains(skills, s => s.Category == "Business");
            Assert.Contains(skills, s => s.Category == "Soft Skills");

            Assert.Equal("C#", SkillCatalog.GetById(1)?.Name);
            Assert.Equal("ASP.NET Core", SkillCatalog.GetById(2)?.Name);
            Assert.Equal("SQL Server", SkillCatalog.GetById(3)?.Name);
            Assert.Equal("Entity Framework Core", SkillCatalog.GetById(4)?.Name);
            Assert.Equal("JavaScript", SkillCatalog.GetById(5)?.Name);
            Assert.Equal("React", SkillCatalog.GetById(6)?.Name);
        }
    }
}
