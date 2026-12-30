using HireFlow.BLL.Repository.Notification;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HireFlow.BLL.Repository.HiringManager
{
    public class JobOfferService : IJobOfferService
    {
        private readonly AppDbContext _context;
        private readonly INotificationService? _notificationService;

        public JobOfferService(AppDbContext context, INotificationService? notificationService = null)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<JobOfferDto?> GetByIdAsync(int id)
        {
            var offer = await _context.JobOffers
                .AsNoTracking()
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (offer == null)
                return null;

            var jobTitle = await GetJobTitleAsync(offer.JobApplication?.JobPostingId);
            return MapToDto(offer, jobTitle);
        }

        public async Task<List<JobOfferDto>> GetAllAsync()
        {
            var offers = await _context.JobOffers
                .AsNoTracking()
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var jobTitles = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id, j => j.Title);

            return offers.Select(o =>
            {
                var jobId = o.JobApplication?.JobPostingId ?? 0;
                var title = jobTitles.TryGetValue(jobId, out var t) ? t : $"Job #{jobId}";
                return MapToDto(o, title);
            }).ToList();
        }

        public async Task<List<JobOfferDto>> GetByJobApplicationAsync(int jobApplicationId)
        {
            var offers = await _context.JobOffers
                .AsNoTracking()
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .Where(x => x.JobApplicationId == jobApplicationId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            var jobTitles = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id, j => j.Title);

            return offers.Select(o =>
            {
                var jobId = o.JobApplication?.JobPostingId ?? 0;
                var title = jobTitles.TryGetValue(jobId, out var t) ? t : $"Job #{jobId}";
                return MapToDto(o, title);
            }).ToList();
        }

        public async Task<JobOfferDto> CreateAsync(CreateJobOfferDto dto)
        {
            if (dto.OfferedSalary <= 0)
                throw new ArgumentException("Offered salary must be greater than zero.");

            var offer = new JobOffer
            {
                JobApplicationId = dto.JobApplicationId,
                OfferedSalary = dto.OfferedSalary,
                JoiningDate = dto.JoiningDate,
                OfferTerms = dto.OfferTerms,
                Status = "Pending",
                SentAt = DateTime.UtcNow
            };

            _context.JobOffers.Add(offer);

            var app = await _context.JobApplications
                .Include(a => a.CandidateProfile)
                .FirstOrDefaultAsync(a => a.Id == dto.JobApplicationId);

            if (app != null)
            {
                app.CurrentStage = ApplicationStage.OfferSent;
                app.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            var jobTitle = await GetJobTitleAsync(app?.JobPostingId);
            if (_notificationService != null &&
                app?.CandidateProfile != null &&
                !string.IsNullOrWhiteSpace(app.CandidateProfile.UserId))
            {
                _notificationService.Create(
                    app.CandidateProfile.UserId,
                    $"You have received a job offer for {jobTitle}! Please review and respond in your application.");
            }

            return (await GetByIdAsync(offer.Id)) ?? MapToDto(offer, jobTitle);
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            var allowedStatuses = new[] { "Pending", "Accepted", "Declined" };
            if (!allowedStatuses.Contains(status))
                throw new ArgumentException("Invalid offer status.");

            var offer = await _context.JobOffers
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (offer == null)
                return false;

            offer.Status = status;
            offer.RespondedAt = DateTime.UtcNow;

            if (offer.JobApplication != null)
            {
                if (status == "Accepted")
                    offer.JobApplication.CurrentStage = ApplicationStage.Hired;
                offer.JobApplication.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            if (_notificationService != null &&
                offer.JobApplication?.CandidateProfile != null &&
                !string.IsNullOrWhiteSpace(offer.JobApplication.CandidateProfile.UserId))
            {
                var jobTitle = await GetJobTitleAsync(offer.JobApplication.JobPostingId);
                _notificationService.Create(
                    offer.JobApplication.CandidateProfile.UserId,
                    $"Your job offer status for {jobTitle} has been updated to {status}.");
            }

            return true;
        }

        private async Task<string> GetJobTitleAsync(int? jobPostingId)
        {
            if (!jobPostingId.HasValue)
                return "the position";

            return await _context.JobPostings
                .Where(j => j.Id == jobPostingId.Value)
                .Select(j => j.Title)
                .FirstOrDefaultAsync() ?? $"Job #{jobPostingId.Value}";
        }

        private static JobOfferDto MapToDto(JobOffer offer, string jobTitle)
        {
            return new JobOfferDto
            {
                Id = offer.Id,
                JobApplicationId = offer.JobApplicationId,
                CandidateName = offer.JobApplication?.CandidateProfile?.User?.FullName ?? string.Empty,
                JobTitle = jobTitle,
                OfferedSalary = offer.OfferedSalary,
                JoiningDate = offer.JoiningDate,
                OfferTerms = offer.OfferTerms,
                Status = offer.Status,
                SentAt = offer.SentAt,
                RespondedAt = offer.RespondedAt
            };
        }
    }
}
