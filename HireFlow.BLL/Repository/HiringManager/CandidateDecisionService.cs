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
    public class CandidateDecisionService : ICandidateDecisionService
    {
        private readonly AppDbContext _context;
        private readonly INotificationService? _notificationService;

        public CandidateDecisionService(AppDbContext context, INotificationService? notificationService = null)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<List<CandidateDecisionDto>> GetAllAsync()
        {
            var decisions = await _context.CandidateDecisions
                .AsNoTracking()
                .Include(d => d.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .OrderByDescending(d => d.DecisionDate)
                .ToListAsync();

            var jobTitles = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id, j => j.Title);

            var latestEvalByApp = await GetLatestEvaluationsByAppAsync();

            return decisions.Select(d =>
            {
                var jobId = d.JobApplication?.JobPostingId ?? 0;
                var title = jobTitles.TryGetValue(jobId, out var t) ? t : $"Job #{jobId}";
                latestEvalByApp.TryGetValue(d.JobApplicationId, out var eval);
                return MapToDto(d, title, eval);
            }).ToList();
        }

        public async Task<CandidateDecisionDto?> GetByApplicationIdAsync(int jobApplicationId)
        {
            var decision = await _context.CandidateDecisions
                .AsNoTracking()
                .Include(d => d.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .FirstOrDefaultAsync(x => x.JobApplicationId == jobApplicationId);

            if (decision == null)
                return null;

            var jobId = decision.JobApplication?.JobPostingId;
            var title = jobId.HasValue
                ? await _context.JobPostings.Where(j => j.Id == jobId.Value).Select(j => j.Title).FirstOrDefaultAsync() ?? $"Job #{jobId.Value}"
                : "the position";

            var latestEvalByApp = await GetLatestEvaluationsByAppAsync();
            latestEvalByApp.TryGetValue(jobApplicationId, out var eval);
            return MapToDto(decision, title, eval);
        }

        public async Task<CandidateDecisionDto> SaveDecisionAsync(CreateCandidateDecisionDto dto)
        {
            if (dto.JobApplicationId <= 0)
                throw new ArgumentException("Invalid Job Application ID.");

            if (string.IsNullOrWhiteSpace(dto.Decision) ||
                (dto.Decision != "Selected" && dto.Decision != "Rejected"))
            {
                throw new ArgumentException("Decision must be Selected or Rejected.");
            }

            if (string.IsNullOrWhiteSpace(dto.DecisionBy))
                throw new ArgumentException("Decision By is required.");

            var decision = await _context.CandidateDecisions
                .FirstOrDefaultAsync(x => x.JobApplicationId == dto.JobApplicationId);

            if (decision == null)
            {
                decision = new CandidateDecision
                {
                    JobApplicationId = dto.JobApplicationId
                };
                _context.CandidateDecisions.Add(decision);
            }

            decision.Decision = dto.Decision;
            decision.Remarks = dto.Remarks;
            decision.DecisionBy = dto.DecisionBy;
            decision.DecisionDate = DateTime.UtcNow;

            var app = await _context.JobApplications
                .Include(a => a.CandidateProfile)
                .FirstOrDefaultAsync(a => a.Id == dto.JobApplicationId);

            if (app != null)
            {
                if (dto.Decision == "Rejected")
                    app.CurrentStage = ApplicationStage.Rejected;
                app.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            if (_notificationService != null &&
                app?.CandidateProfile != null &&
                !string.IsNullOrWhiteSpace(app.CandidateProfile.UserId))
            {
                var jobTitle = await _context.JobPostings
                    .Where(j => j.Id == app.JobPostingId)
                    .Select(j => j.Title)
                    .FirstOrDefaultAsync() ?? $"Job #{app.JobPostingId}";

                var message = dto.Decision == "Selected"
                    ? $"Congratulations! You have been selected to proceed for {jobTitle}."
                    : $"Update on your application for {jobTitle}: you were not selected to move forward.";

                _notificationService.Create(app.CandidateProfile.UserId, message);
            }

            return (await GetByApplicationIdAsync(decision.JobApplicationId))
                ?? MapToDto(decision, "the position", null);
        }

        private async Task<Dictionary<int, (double Score, string Recommendation)>> GetLatestEvaluationsByAppAsync()
        {
            var evals = await _context.CandidateEvaluations
                .AsNoTracking()
                .Include(e => e.Interview)
                .OrderByDescending(e => e.EvaluatedAt)
                .ToListAsync();

            var map = new Dictionary<int, (double, string)>();
            foreach (var e in evals)
            {
                var appId = e.Interview?.JobApplicationId ?? 0;
                if (appId > 0 && !map.ContainsKey(appId))
                {
                    map[appId] = (e.OverallScore, e.Recommendation);
                }
            }
            return map;
        }

        private static CandidateDecisionDto MapToDto(
            CandidateDecision decision,
            string jobTitle,
            (double Score, string Recommendation)? eval)
        {
            return new CandidateDecisionDto
            {
                Id = decision.Id,
                JobApplicationId = decision.JobApplicationId,
                CandidateName = decision.JobApplication?.CandidateProfile?.User?.FullName ?? string.Empty,
                JobTitle = jobTitle,
                OverallScore = eval?.Score,
                EvaluationRecommendation = eval?.Recommendation,
                Decision = decision.Decision,
                Remarks = decision.Remarks,
                DecisionBy = decision.DecisionBy,
                DecisionDate = decision.DecisionDate
            };
        }
    }
}
