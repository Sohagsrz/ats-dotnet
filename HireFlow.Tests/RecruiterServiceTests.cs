using AutoMapper;
using HireFlow.BLL.Mapping;
using HireFlow.BLL.Repository.Candidate;
using HireFlow.BLL.Repository.HiringManager;
using HireFlow.BLL.Repository.Notification;
using HireFlow.BLL.Repository.Recruiter;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using System.Threading.Tasks;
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

        [Fact]
        public async Task FullHiringJourney_UpdatesApplicationStagesAndSendsNotifications()
        {
            using var ctx = CreateTestContext();
            var mapper = CreateMapper();
            INotificationService notifService = new NotificationService(ctx, mapper);
            IInterviewService interviewService = new InterviewService(ctx, notifService);
            ICandidateEvaluationService evalService = new CandidateEvaluationService(ctx, notifService);
            IJobOfferService offerService = new JobOfferService(ctx, notifService);
            IApplicantPortalService portalService = new ApplicantPortalService(ctx, notifService);

            var interview = await interviewService.ScheduleAsync(new CreateInterviewDto
            {
                JobApplicationId = 1,
                InterviewerId = "Jannatul (HM)",
                ScheduledDate = new DateTime(2027, 1, 15),
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(15, 0, 0),
                Mode = "Online",
                MeetingLinkOrLocation = "https://meet.google.com/test-hf"
            });

            Assert.Equal(ApplicationStage.InterviewScheduled, ctx.JobApplications.Find(1)!.CurrentStage);

            var eval = await evalService.CreateAsync(new CreateCandidateEvaluationDto
            {
                InterviewId = interview.Id,
                EvaluatorId = "Jannatul (HM)",
                TechnicalScore = 5,
                CommunicationScore = 5,
                ProblemSolvingScore = 4,
                CulturalFitScore = 5,
                Comments = "Great candidate"
            });

            Assert.Equal(4.75, eval.OverallScore);
            Assert.Equal("Strong Hire", eval.Recommendation);
            Assert.Equal(ApplicationStage.Evaluated, ctx.JobApplications.Find(1)!.CurrentStage);

            var offer = await offerService.CreateAsync(new CreateJobOfferDto
            {
                JobApplicationId = 1,
                OfferedSalary = 95000,
                JoiningDate = new DateTime(2027, 2, 1),
                OfferTerms = "Full-Time"
            });

            Assert.Equal("Pending", offer.Status);
            Assert.Equal(ApplicationStage.OfferSent, ctx.JobApplications.Find(1)!.CurrentStage);

            var fetchedOffer = portalService.GetOffer("seed-candidate-1", 1);
            Assert.NotNull(fetchedOffer);
            Assert.Equal(offer.Id, fetchedOffer!.Id);

            var response = portalService.RespondToOffer("seed-candidate-1", 1, accept: true);
            Assert.True(response.Success);
            Assert.Equal("Accepted", response.Data!.Status);
            Assert.Equal(ApplicationStage.Hired, ctx.JobApplications.Find(1)!.CurrentStage);
        }

        [Fact]
        public void CommonCatalogs_PreserveSeededIds_AndIncludeAllRequiredOptions()
        {
            var departments = DepartmentCatalog.GetAll();
            Assert.True(departments.Count >= 10);
            Assert.Equal("Software Engineering", DepartmentCatalog.GetName(1));
            Assert.Equal("Product & Web", DepartmentCatalog.GetName(2));
            Assert.Equal("Data & Cloud", DepartmentCatalog.GetName(3));

            var locations = LocationCatalog.GetAllNames();
            Assert.Contains("Dhaka", locations);
            Assert.Contains("Chattogram", locations);
            Assert.Contains("Remote", locations);
            Assert.Contains("Hybrid", locations);
            Assert.Contains("Sylhet", locations);

            Assert.Equal("Full-Time", JobTypeCatalog.GetDisplayName(0));
            Assert.Equal("Part-Time", JobTypeCatalog.GetDisplayName(1));
            Assert.Equal("Contract", JobTypeCatalog.GetDisplayName(2));
            Assert.Equal("Internship", JobTypeCatalog.GetDisplayName(3));
            Assert.Equal("Remote", JobTypeCatalog.GetDisplayName(4));
            Assert.Equal(JobType.FullTime, JobTypeCatalog.Parse("Full-Time"));
            Assert.Equal(JobType.Onsite, JobTypeCatalog.Parse("Onsite"));
        }

        [Fact]
        public void PipelineService_PopulatesDepartmentLocationAndJobType()
        {
            using var ctx = CreateTestContext();
            INotificationService notifService = new NotificationService(ctx, CreateMapper());
            IPipelineService pipeline = new PipelineService(ctx, notifService);

            var applicants = pipeline.GetAllApplicants(jobId: 1);
            Assert.NotEmpty(applicants);

            var first = applicants[0];
            Assert.Equal("Software Engineering", first.DepartmentName);
            Assert.Equal("Dhaka", first.Location);
            Assert.Equal("Full-Time", first.JobType);
        }
    }
}
