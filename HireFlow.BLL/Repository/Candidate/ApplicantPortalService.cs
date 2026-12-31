using HireFlow.BLL.Repository.Notification;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HireFlow.BLL.Repository.Candidate
{
    public class ApplicantPortalService : IApplicantPortalService
    {
        private readonly AppDbContext dbContext;
        private readonly INotificationService notificationService;

        public ApplicantPortalService(AppDbContext dbContext, INotificationService notificationService)
        {
            this.dbContext = dbContext;
            this.notificationService = notificationService;
        }

        public List<ApplicantInterviewReadDTO> GetInterviews(string userId, int applicationId)
        {
            if (GetOwnedSentApplication(userId, applicationId) == null)
                return new List<ApplicantInterviewReadDTO>();

            return this.dbContext.Interviews
                .Where(x => x.JobApplicationId == applicationId)
                .OrderBy(x => x.ScheduledDate)
                .ThenBy(x => x.StartTime)
                .Select(x => new ApplicantInterviewReadDTO
                {
                    Id = x.Id,
                    JobApplicationId = x.JobApplicationId,
                    InterviewerName = x.InterviewerId,
                    ScheduledDate = x.ScheduledDate,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    Mode = x.Mode,
                    MeetingLinkOrLocation = x.MeetingLinkOrLocation ?? string.Empty,
                    Status = x.Status,
                    Notes = x.Notes
                })
                .ToList();
        }

        public ApplicantOfferReadDTO? GetOffer(string userId, int applicationId)
        {
            if (GetOwnedSentApplication(userId, applicationId) == null)
                return null;

            var offer = this.dbContext.JobOffers
                .Where(x => x.JobApplicationId == applicationId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            if (offer == null)
                return null;

            return MapOffer(offer);
        }

        public (bool Success, string? ErrorMessage, ApplicantOfferReadDTO? Data) RespondToOffer(string userId, int applicationId, bool accept)
        {
            var application = GetOwnedSentApplication(userId, applicationId);
            if (application == null)
                return (false, "Active job application not found.", null);

            var offer = this.dbContext.JobOffers
                .Where(x => x.JobApplicationId == applicationId)
                .OrderByDescending(x => x.Id)
                .FirstOrDefault();

            if (offer == null)
                return (false, "No job offer found for this application.", null);

            if (!string.Equals(offer.Status, "Pending", StringComparison.OrdinalIgnoreCase))
                return (false, $"You have already {offer.Status.ToLowerInvariant()} this offer.", null);

            var now = DateTime.UtcNow;
            offer.Status = accept ? "Accepted" : "Declined";
            offer.RespondedAt = now;

            if (accept)
                application.CurrentStage = ApplicationStage.Hired;

            application.UpdatedAt = now;
            this.dbContext.SaveChanges();

            var jobTitle = this.dbContext.JobPostings
                .Where(j => j.Id == application.JobPostingId)
                .Select(j => j.Title)
                .FirstOrDefault() ?? $"Job #{application.JobPostingId}";

            var message = accept
                ? $"Congratulations! You accepted the job offer for {jobTitle}."
                : $"You declined the job offer for {jobTitle}.";

            this.notificationService.Create(userId, message);

            return (true, null, MapOffer(offer));
        }

        private JobApplication? GetOwnedSentApplication(string userId, int applicationId)
        {
            var profile = this.dbContext.CandidateProfiles.FirstOrDefault(x => x.UserId == userId);
            if (profile == null)
                return null;

            return this.dbContext.JobApplications.FirstOrDefault(x =>
                x.Id == applicationId &&
                x.CandidateProfileId == profile.Id &&
                x.SubmissionStatus == CandidateApplicationStatus.Send);
        }

        private static ApplicantOfferReadDTO MapOffer(JobOffer offer)
        {
            return new ApplicantOfferReadDTO
            {
                Id = offer.Id,
                JobApplicationId = offer.JobApplicationId,
                OfferedSalary = offer.OfferedSalary,
                JoiningDate = offer.JoiningDate,
                OfferTerms = offer.OfferTerms ?? string.Empty,
                Status = offer.Status,
                SentAt = offer.SentAt ?? DateTime.UtcNow,
                RespondedAt = offer.RespondedAt
            };
        }
    }
}
