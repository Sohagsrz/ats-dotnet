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
                .Include(d => d.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.Skills)
                .OrderByDescending(d => d.DecisionDate)
                .ToListAsync();

            var jobs = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id);

            var latestEvalByApp = await GetLatestEvaluationsByAppAsync();

            return decisions.Select(d =>
            {
                var jobId = d.JobApplication?.JobPostingId ?? 0;
                jobs.TryGetValue(jobId, out var job);
                latestEvalByApp.TryGetValue(d.JobApplicationId, out var eval);
                return MapToDto(d, job, eval);
            }).ToList();
        }

        public async Task<CandidateDecisionDto?> GetByApplicationIdAsync(int jobApplicationId)
        {
            var decision = await _context.CandidateDecisions
                .AsNoTracking()
                .Include(d => d.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .Include(d => d.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.Skills)
                .FirstOrDefaultAsync(x => x.JobApplicationId == jobApplicationId);

            if (decision == null)
                return null;

            var jobId = decision.JobApplication?.JobPostingId;
            var job = jobId.HasValue
                ? await _context.JobPostings.AsNoTracking().FirstOrDefaultAsync(j => j.Id == jobId.Value)
                : null;

            var latestEvalByApp = await GetLatestEvaluationsByAppAsync();
            latestEvalByApp.TryGetValue(jobApplicationId, out var eval);
            return MapToDto(decision, job, eval);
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
                ?? MapToDto(decision, null, null);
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
            JobPosting? job,
            (double Score, string Recommendation)? eval)
        {
            var skillMap = SkillCatalog.GetNameMap();
            var skills = decision.JobApplication?.CandidateProfile?.Skills?
                .Where(s => skillMap.ContainsKey(s.SkillId))
                .Select(s => skillMap[s.SkillId])
                .Distinct(StringComparer.OrdinalIgnoreCase) ?? Enumerable.Empty<string>();

            return new CandidateDecisionDto
            {
                Id = decision.Id,
                JobApplicationId = decision.JobApplicationId,
                JobPostingId = job?.Id ?? decision.JobApplication?.JobPostingId ?? 0,
                CandidateName = decision.JobApplication?.CandidateProfile?.User?.FullName ?? string.Empty,
                JobTitle = job?.Title ?? $"Job #{decision.JobApplication?.JobPostingId ?? 0}",
                DepartmentName = job != null ? DepartmentCatalog.GetName(job.DepartmentId) : string.Empty,
                Location = job?.Location ?? string.Empty,
                JobType = job != null ? JobTypeCatalog.GetDisplayName(job.JobType) : string.Empty,
                Skills = string.Join(", ", skills),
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
