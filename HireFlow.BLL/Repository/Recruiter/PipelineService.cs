using HireFlow.BLL.Repository.Notification;
using HireFlow.BLL.Repository.Storage;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.Common.Utilities;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HireFlow.BLL.Repository.Recruiter
{
    public class PipelineService : IPipelineService
    {
        private readonly AppDbContext dbContext;
        private readonly INotificationService notificationService;
        private readonly IFileStorageService? fileStorageService;

        private static readonly IReadOnlyDictionary<int, string> KnownSkills = SkillCatalog.GetNameMap();

        public PipelineService(
            AppDbContext dbContext,
            INotificationService notificationService,
            IFileStorageService? fileStorageService = null)
        {
            this.dbContext = dbContext;
            this.notificationService = notificationService;
            this.fileStorageService = fileStorageService;
        }

        public DashboardDTO GetDashboard()
        {
            var activeJobs = this.dbContext.JobPostings.Count(j => j.Status == 1);
            var sentApps = this.dbContext.JobApplications
                .Where(a => a.SubmissionStatus == CandidateApplicationStatus.Send)
                .ToList();

            return new DashboardDTO
            {
                ActiveJobsCount = activeJobs,
                NewApplicationsCount = sentApps.Count(a => a.CurrentStage == ApplicationStage.Applied),
                PendingScreeningCount = sentApps.Count(a => a.CurrentStage == ApplicationStage.Screening),
                ShortlistedCount = sentApps.Count(a => a.CurrentStage == ApplicationStage.Shortlisted)
            };
        }

        public List<ApplicantDTO> GetApplicantsForJob(
            int jobPostingId,
            string? skill = null,
            int? minExperience = null,
            int? stage = null,
            string? search = null)
        {
            var job = this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .FirstOrDefault(j => j.Id == jobPostingId);

            if (job == null)
                return new List<ApplicantDTO>();

            var apps = this.dbContext.JobApplications
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.User)
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.Skills)
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.Education)
                .Where(a => a.JobPostingId == jobPostingId && a.SubmissionStatus == CandidateApplicationStatus.Send)
                .ToList();

            var list = apps.Select(a => MapToApplicantDto(a, job)).ToList();

            if (!string.IsNullOrWhiteSpace(skill))
                list = list.Where(a => a.Skills.Contains(skill, StringComparison.OrdinalIgnoreCase)).ToList();

            if (minExperience.HasValue)
                list = list.Where(a => a.ExperienceYears >= minExperience.Value).ToList();

            if (stage.HasValue)
                list = list.Where(a => (int)a.Stage == stage.Value).ToList();

            if (!string.IsNullOrWhiteSpace(search))
                list = list.Where(a =>
                    a.ApplicantName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    a.ApplicantEmail.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

            return list.OrderByDescending(a => a.MatchPercentage).ThenByDescending(a => a.AppliedAt).ToList();
        }

        public List<ApplicantDTO> GetAllApplicants(int? jobId = null)
        {
            var jobs = this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .ToDictionary(j => j.Id);

            var query = this.dbContext.JobApplications
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.User)
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.Skills)
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.Education)
                .Where(a => a.SubmissionStatus == CandidateApplicationStatus.Send);

            if (jobId.HasValue)
                query = query.Where(a => a.JobPostingId == jobId.Value);

            var apps = query.OrderByDescending(a => a.AppliedAt).ToList();
            return apps.Select(a =>
            {
                jobs.TryGetValue(a.JobPostingId, out var job);
                return MapToApplicantDto(a, job);
            }).ToList();
        }

        public ApplicantDTO? GetApplicantById(int id)
        {
            var app = this.dbContext.JobApplications
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.User)
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.Skills)
                .Include(a => a.CandidateProfile)
                    .ThenInclude(p => p.Education)
                .FirstOrDefault(a => a.Id == id && a.SubmissionStatus == CandidateApplicationStatus.Send);

            if (app == null)
                return null;

            var job = this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .FirstOrDefault(j => j.Id == app.JobPostingId);

            return MapToApplicantDto(app, job);
        }

        public (string? ResumeFilePath, string? ResumeFileName) GetResumeInfo(int applicationId)
        {
            var app = this.dbContext.JobApplications
                .FirstOrDefault(a => a.Id == applicationId && a.SubmissionStatus == CandidateApplicationStatus.Send);

            if (app == null)
                return (null, null);

            return (app.ResumeFilePath, app.ResumeFileName);
        }

        public bool UpdateStage(int id, ApplicationStage newStage, string? screeningNotes)
        {
            var app = this.dbContext.JobApplications
                .Include(a => a.CandidateProfile)
                .FirstOrDefault(a => a.Id == id && a.SubmissionStatus == CandidateApplicationStatus.Send);

            if (app == null)
                return false;

            app.CurrentStage = newStage;
            if (!string.IsNullOrWhiteSpace(screeningNotes))
                app.RecruiterNotes = screeningNotes.Trim();
            app.UpdatedAt = DateTime.UtcNow;

            this.dbContext.SaveChanges();

            var jobTitle = this.dbContext.JobPostings
                .Where(j => j.Id == app.JobPostingId)
                .Select(j => j.Title)
                .FirstOrDefault() ?? $"Job #{app.JobPostingId}";

            if (app.CandidateProfile != null && !string.IsNullOrWhiteSpace(app.CandidateProfile.UserId))
            {
                this.notificationService.Create(
                    app.CandidateProfile.UserId,
                    $"Your application for {jobTitle} has been updated to {newStage}.");
            }

            return true;
        }

        public ApplicantDTO? AnalyzeWithAI(int id)
        {
            return GetApplicantById(id);
        }

        private ApplicantDTO MapToApplicantDto(JobApplication app, JobPosting? job)
        {
            var profile = app.CandidateProfile;
            var candidateSkillIds = profile?.Skills?.Select(s => s.SkillId).ToHashSet() ?? new HashSet<int>();
            var resumeText = ExtractResumeText(app.ResumeFilePath);
            var combinedText = string.Join(" ", new[] { app.ApplicationStatement, resumeText }.Where(s => !string.IsNullOrWhiteSpace(s)));

            var candidateSkillNames = candidateSkillIds
                .Where(id => KnownSkills.ContainsKey(id))
                .Select(id => KnownSkills[id])
                .ToList();

            if (!string.IsNullOrWhiteSpace(resumeText))
            {
                foreach (var kvp in KnownSkills)
                {
                    if (!candidateSkillIds.Contains(kvp.Key) && ContainsSkill(resumeText, kvp.Value))
                    {
                        candidateSkillNames.Add(kvp.Value);
                    }
                }
            }

            var educationText = profile?.Education?.FirstOrDefault() is { } edu
                ? $"{edu.DegreeName} ({edu.Institution})"
                : string.Empty;

            var matchPercentage = CalculateMatchPercentage(candidateSkillIds, combinedText, job);

            return new ApplicantDTO
            {
                Id = app.Id,
                JobPostingId = app.JobPostingId,
                JobTitle = job?.Title ?? $"Job #{app.JobPostingId}",
                DepartmentId = job?.DepartmentId ?? 0,
                DepartmentName = job != null ? DepartmentCatalog.GetName(job.DepartmentId) : string.Empty,
                Location = job?.Location ?? string.Empty,
                JobType = job != null ? JobTypeCatalog.GetDisplayName(job.JobType) : string.Empty,
                UserId = profile?.UserId ?? string.Empty,
                ApplicantName = profile?.User?.FullName ?? "Candidate",
                ApplicantEmail = profile?.User?.Email ?? string.Empty,
                ExperienceYears = profile?.ExperienceYears ?? 0,
                Skills = string.Join(", ", candidateSkillNames.Distinct(StringComparer.OrdinalIgnoreCase)),
                Education = educationText,
                ResumeFileName = app.ResumeFileName ?? string.Empty,
                HasResume = !string.IsNullOrWhiteSpace(app.ResumeFilePath),
                Stage = app.CurrentStage ?? ApplicationStage.Applied,
                MatchPercentage = matchPercentage,
                ScreeningNotes = app.RecruiterNotes ?? string.Empty,
                AppliedAt = app.AppliedAt ?? app.UpdatedAt
            };
        }

        private string ExtractResumeText(string? resumeFilePath)
        {
            if (this.fileStorageService == null || string.IsNullOrWhiteSpace(resumeFilePath))
                return string.Empty;

            try
            {
                var physicalPath = this.fileStorageService.GetPhysicalPath(resumeFilePath);
                return CVTextExtractor.ExtractText(physicalPath);
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool ContainsSkill(string text, string skillName)
        {
            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(skillName))
                return false;

            if (skillName.Length <= 2)
            {
                var pattern = $@"(?<![A-Za-z0-9]){Regex.Escape(skillName)}(?![A-Za-z0-9])";
                return Regex.IsMatch(text, pattern, RegexOptions.IgnoreCase);
            }

            return text.Contains(skillName, StringComparison.OrdinalIgnoreCase);
        }

        private static int CalculateMatchPercentage(HashSet<int> candidateSkillIds, string? text, JobPosting? job)
        {
            var requiredSkillIds = job?.RequiredSkills?.Select(r => r.SkillId).Distinct().ToList() ?? new List<int>();
            if (requiredSkillIds.Count == 0)
                return candidateSkillIds.Count > 0 ? 75 : 25;

            var safeText = text ?? string.Empty;
            int matched = 0;
            foreach (var reqId in requiredSkillIds)
            {
                if (candidateSkillIds.Contains(reqId))
                {
                    matched++;
                }
                else if (KnownSkills.TryGetValue(reqId, out var name) &&
                         ContainsSkill(safeText, name))
                {
                    matched++;
                }
            }

            return (int)Math.Round((double)matched / requiredSkillIds.Count * 100);
        }
    }
}
