// =============================================================================
// TEMPORARY MOCK / DUMMY DATA — DO NOT RELY ON OR EXTEND THIS FILE
// =============================================================================
// Intended for teammates (Jannatul, Sohag) and AI coding agents:
// - This class is a temporary in-memory placeholder created only so the
//   applicant portal Interview Details and Job Offer Accept/Decline UI/API can
//   be built and demoed before the real Interview and JobOffer tables exist.
// - It is NOT the real database schema, enum definition, or source of truth.
// - Do NOT reference, reuse, or modify this file for your own modules.
// - Build your own real EF Core entities, shared enums (InterviewMode,
//   InterviewStatus, OfferStatus), DbSets, migrations, and BLL services
//   according to Docs/jannatul.md and Docs/sohag.md.
// - This file will be deleted and swapped for the real EF-backed implementation
//   once those modules are merged (see HireFlow.API/Program.cs DI registration).
// =============================================================================

using HireFlow.BLL.Repository.Notification;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HireFlow.BLL.Repository.Application
{
    public class MockApplicantPortalService : IApplicantPortalService
    {
        private static readonly object SyncLock = new object();
        private static readonly List<ApplicantInterviewReadDTO> Interviews = BuildSeedInterviews();
        private static readonly List<ApplicantOfferReadDTO> Offers = BuildSeedOffers();

        private readonly AppDbContext dbContext;
        private readonly INotificationService notificationService;

        public MockApplicantPortalService(AppDbContext dbContext, INotificationService notificationService)
        {
            this.dbContext = dbContext;
            this.notificationService = notificationService;
        }

        public List<ApplicantInterviewReadDTO> GetInterviews(string userId, int applicationId)
        {
            if (GetOwnedSentApplication(userId, applicationId) == null)
                return new List<ApplicantInterviewReadDTO>();

            lock (SyncLock)
            {
                return Interviews
                    .Where(x => x.JobApplicationId == applicationId)
                    .OrderBy(x => x.ScheduledDate)
                    .ThenBy(x => x.StartTime)
                    .ToList();
            }
        }

        public ApplicantOfferReadDTO? GetOffer(string userId, int applicationId)
        {
            if (GetOwnedSentApplication(userId, applicationId) == null)
                return null;

            lock (SyncLock)
            {
                return Offers.FirstOrDefault(x => x.JobApplicationId == applicationId);
            }
        }

        public (bool Success, string? ErrorMessage, ApplicantOfferReadDTO? Data) RespondToOffer(string userId, int applicationId, bool accept)
        {
            var application = GetOwnedSentApplication(userId, applicationId);
            if (application == null)
                return (false, "Active job application not found.", null);

            ApplicantOfferReadDTO? offer;
            lock (SyncLock)
            {
                offer = Offers.FirstOrDefault(x => x.JobApplicationId == applicationId);
                if (offer == null)
                    return (false, "No job offer found for this application.", null);

                if (offer.Status != "Pending")
                    return (false, $"You have already {offer.Status.ToLowerInvariant()} this offer.", null);

                offer.Status = accept ? "Accepted" : "Declined";
                offer.RespondedAt = DateTime.UtcNow;
            }

            if (accept)
            {
                application.CurrentStage = ApplicationStage.Hired;
                application.UpdatedAt = DateTime.UtcNow;
                this.dbContext.SaveChanges();
                this.notificationService.Create(userId, $"Congratulations! You accepted the job offer for Job #{application.JobPostingId}.");
            }
            else
            {
                application.UpdatedAt = DateTime.UtcNow;
                this.dbContext.SaveChanges();
                this.notificationService.Create(userId, $"You declined the job offer for Job #{application.JobPostingId}.");
            }

            return (true, null, offer);
        }

        private HireFlow.DAL.EF.Models.JobApplication? GetOwnedSentApplication(string userId, int applicationId)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return null;

            return this.dbContext.JobApplications.FirstOrDefault(x =>
                x.Id == applicationId &&
                x.CandidateProfileId == profile.Id &&
                x.SubmissionStatus == CandidateApplicationStatus.Send);
        }

        private static List<ApplicantInterviewReadDTO> BuildSeedInterviews()
        {
            return new List<ApplicantInterviewReadDTO>
            {
                new ApplicantInterviewReadDTO
                {
                    Id = 1,
                    JobApplicationId = 1,
                    InterviewerName = "Mahmudul Hasan (Engineering Lead)",
                    ScheduledDate = new DateTime(2027, 1, 5),
                    StartTime = new TimeSpan(11, 0, 0),
                    EndTime = new TimeSpan(12, 0, 0),
                    Mode = "Online",
                    MeetingLinkOrLocation = "https://meet.google.com/hireflow-bd-dotnet",
                    Status = "Scheduled",
                    Notes = "Technical system design and ASP.NET Core Web API discussion."
                },
                new ApplicantInterviewReadDTO
                {
                    Id = 2,
                    JobApplicationId = 3,
                    InterviewerName = "Sadia Afrin (Senior Backend Engineer)",
                    ScheduledDate = new DateTime(2027, 1, 8),
                    StartTime = new TimeSpan(15, 0, 0),
                    EndTime = new TimeSpan(15, 45, 0),
                    Mode = "Onsite",
                    MeetingLinkOrLocation = "Level 6, Navana Tower, Gulshan-1, Dhaka",
                    Status = "Scheduled",
                    Notes = "Please bring your university transcript and a valid photo ID."
                }
            };
        }

        private static List<ApplicantOfferReadDTO> BuildSeedOffers()
        {
            return new List<ApplicantOfferReadDTO>
            {
                new ApplicantOfferReadDTO
                {
                    Id = 1,
                    JobApplicationId = 1,
                    OfferedSalary = 95000,
                    JoiningDate = new DateTime(2027, 2, 1),
                    OfferTerms = "Full-Time permanent position (Dhaka Hybrid), 2 annual festival bonuses, medical coverage, and 15 days paid annual leave.",
                    Status = "Pending",
                    SentAt = new DateTime(2026, 12, 26, 10, 0, 0, DateTimeKind.Utc)
                }
            };
        }
    }
}
