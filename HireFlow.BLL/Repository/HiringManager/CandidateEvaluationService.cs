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
    public class CandidateEvaluationService : ICandidateEvaluationService
    {
        private readonly AppDbContext _context;
        private readonly INotificationService? _notificationService;

        public CandidateEvaluationService(AppDbContext context, INotificationService? notificationService = null)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<List<CandidateEvaluationDto>> GetAllAsync()
        {
            var evaluations = await _context.CandidateEvaluations
                .AsNoTracking()
                .Include(e => e.Interview)
                    .ThenInclude(i => i!.JobApplication)
                        .ThenInclude(a => a!.CandidateProfile)
                            .ThenInclude(p => p!.User)
                .Include(e => e.Interview)
                    .ThenInclude(i => i!.JobApplication)
                        .ThenInclude(a => a!.CandidateProfile)
                            .ThenInclude(p => p!.Skills)
                .OrderByDescending(e => e.EvaluatedAt)
                .ToListAsync();

            var jobs = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id);

            return evaluations.Select(e =>
            {
                var jobId = e.Interview?.JobApplication?.JobPostingId ?? 0;
                jobs.TryGetValue(jobId, out var job);
                return MapToDto(e, job);
            }).ToList();
        }

        public async Task<CandidateEvaluationDto?> GetByIdAsync(int id)
        {
            var evaluation = await _context.CandidateEvaluations
                .AsNoTracking()
                .Include(e => e.Interview)
                    .ThenInclude(i => i!.JobApplication)
                        .ThenInclude(a => a!.CandidateProfile)
                            .ThenInclude(p => p!.User)
                .Include(e => e.Interview)
                    .ThenInclude(i => i!.JobApplication)
                        .ThenInclude(a => a!.CandidateProfile)
                            .ThenInclude(p => p!.Skills)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (evaluation == null)
                return null;

            var jobId = evaluation.Interview?.JobApplication?.JobPostingId;
            var job = await GetJobAsync(jobId);
            return MapToDto(evaluation, job);
        }

        public async Task<List<CandidateEvaluationDto>> GetByInterviewAsync(int interviewId)
        {
            var evaluations = await _context.CandidateEvaluations
                .AsNoTracking()
                .Include(e => e.Interview)
                    .ThenInclude(i => i!.JobApplication)
                        .ThenInclude(a => a!.CandidateProfile)
                            .ThenInclude(p => p!.User)
                .Include(e => e.Interview)
                    .ThenInclude(i => i!.JobApplication)
                        .ThenInclude(a => a!.CandidateProfile)
                            .ThenInclude(p => p!.Skills)
                .Where(x => x.InterviewId == interviewId)
                .OrderByDescending(x => x.EvaluatedAt)
                .ToListAsync();

            var jobs = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id);

            return evaluations.Select(e =>
            {
                var jobId = e.Interview?.JobApplication?.JobPostingId ?? 0;
                jobs.TryGetValue(jobId, out var job);
                return MapToDto(e, job);
            }).ToList();
        }

        public async Task<CandidateEvaluationDto> CreateAsync(CreateCandidateEvaluationDto dto)
        {
            ValidateScore(dto.TechnicalScore);
            ValidateScore(dto.CommunicationScore);
            ValidateScore(dto.ProblemSolvingScore);
            ValidateScore(dto.CulturalFitScore);

            var interview = await _context.Interviews
                .Include(i => i.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                .FirstOrDefaultAsync(x => x.Id == dto.InterviewId);

            if (interview == null)
                throw new InvalidOperationException("Interview not found.");

            var overallScore = CalculateOverallScore(
                dto.TechnicalScore,
                dto.CommunicationScore,
                dto.ProblemSolvingScore,
                dto.CulturalFitScore);

            var evaluation = new CandidateEvaluation
            {
                InterviewId = dto.InterviewId,
                EvaluatorId = dto.EvaluatorId,
                TechnicalScore = dto.TechnicalScore,
                CommunicationScore = dto.CommunicationScore,
                ProblemSolvingScore = dto.ProblemSolvingScore,
                CulturalFitScore = dto.CulturalFitScore,
                OverallScore = overallScore,
                Comments = dto.Comments,
                Recommendation = GetRecommendation(overallScore),
                EvaluatedAt = DateTime.UtcNow
            };

            _context.CandidateEvaluations.Add(evaluation);

            if (interview.JobApplication != null)
            {
                interview.JobApplication.CurrentStage = ApplicationStage.Evaluated;
                interview.JobApplication.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            var job = await GetJobAsync(interview.JobApplication?.JobPostingId);
            var jobTitle = job?.Title ?? "the position";
            if (_notificationService != null &&
                interview.JobApplication?.CandidateProfile != null &&
                !string.IsNullOrWhiteSpace(interview.JobApplication.CandidateProfile.UserId))
            {
                _notificationService.Create(
                    interview.JobApplication.CandidateProfile.UserId,
                    $"Your interview evaluation for {jobTitle} has been completed.");
            }

            return (await GetByIdAsync(evaluation.Id)) ?? MapToDto(evaluation, job);
        }

        public double CalculateOverallScore(
            int technicalScore,
            int communicationScore,
            int problemSolvingScore,
            int culturalFitScore)
        {
            ValidateScore(technicalScore);
            ValidateScore(communicationScore);
            ValidateScore(problemSolvingScore);
            ValidateScore(culturalFitScore);

            return Math.Round(
                (technicalScore +
                 communicationScore +
                 problemSolvingScore +
                 culturalFitScore) / 4.0,
                2);
        }

        public string GetRecommendation(double overallScore)
        {
            if (overallScore >= 4.5)
                return "Strong Hire";

            if (overallScore >= 3.5)
                return "Hire";

            if (overallScore >= 2.5)
                return "Hold";

            return "Reject";
        }

        private async Task<JobPosting?> GetJobAsync(int? jobPostingId)
        {
            if (!jobPostingId.HasValue)
                return null;

            return await _context.JobPostings
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == jobPostingId.Value);
        }

        private static void ValidateScore(int score)
        {
            if (score < 1 || score > 5)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(score),
                    "Evaluation score must be between 1 and 5.");
            }
        }

        private static CandidateEvaluationDto MapToDto(CandidateEvaluation evaluation, JobPosting? job)
        {
            var skillMap = SkillCatalog.GetNameMap();
            var skills = evaluation.Interview?.JobApplication?.CandidateProfile?.Skills?
                .Where(s => skillMap.ContainsKey(s.SkillId))
                .Select(s => skillMap[s.SkillId])
                .Distinct(StringComparer.OrdinalIgnoreCase) ?? Enumerable.Empty<string>();

            return new CandidateEvaluationDto
            {
                Id = evaluation.Id,
                InterviewId = evaluation.InterviewId,
                JobApplicationId = evaluation.Interview?.JobApplicationId ?? 0,
                JobPostingId = job?.Id ?? evaluation.Interview?.JobApplication?.JobPostingId ?? 0,
                CandidateName = evaluation.Interview?.JobApplication?.CandidateProfile?.User?.FullName ?? string.Empty,
                JobTitle = job?.Title ?? $"Job #{evaluation.Interview?.JobApplication?.JobPostingId ?? 0}",
                DepartmentName = job != null ? DepartmentCatalog.GetName(job.DepartmentId) : string.Empty,
                Location = job?.Location ?? string.Empty,
                JobType = job != null ? JobTypeCatalog.GetDisplayName(job.JobType) : string.Empty,
                Skills = string.Join(", ", skills),
                EvaluatorId = evaluation.EvaluatorId,
                TechnicalScore = evaluation.TechnicalScore,
                CommunicationScore = evaluation.CommunicationScore,
                ProblemSolvingScore = evaluation.ProblemSolvingScore,
                CulturalFitScore = evaluation.CulturalFitScore,
                OverallScore = evaluation.OverallScore,
                Comments = evaluation.Comments,
                Recommendation = evaluation.Recommendation,
                EvaluatedAt = evaluation.EvaluatedAt
            };
        }
    }
}
