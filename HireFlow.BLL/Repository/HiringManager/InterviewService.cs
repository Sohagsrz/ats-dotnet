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
    public class InterviewService : IInterviewService
    {
        private readonly AppDbContext _context;
        private readonly INotificationService? _notificationService;

        public InterviewService(AppDbContext context, INotificationService? notificationService = null)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public async Task<InterviewDto?> GetByIdAsync(int id)
        {
            var interview = await _context.Interviews
                .AsNoTracking()
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.Skills)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (interview == null)
                return null;

            var job = await GetJobAsync(interview.JobApplication?.JobPostingId);
            return MapToDto(interview, job);
        }

        public async Task<List<InterviewDto>> GetAllAsync()
        {
            var interviews = await _context.Interviews
                .AsNoTracking()
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.Skills)
                .OrderByDescending(x => x.ScheduledDate)
                .ThenBy(x => x.StartTime)
                .ToListAsync();

            var jobs = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id);

            return interviews.Select(x =>
            {
                JobPosting? job = null;
                if (x.JobApplication != null)
                    jobs.TryGetValue(x.JobApplication.JobPostingId, out job);
                return MapToDto(x, job);
            }).ToList();
        }

        public async Task<List<InterviewDto>> GetByJobApplicationAsync(int jobApplicationId)
        {
            var interviews = await _context.Interviews
                .AsNoTracking()
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.User)
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                        .ThenInclude(p => p!.Skills)
                .Where(x => x.JobApplicationId == jobApplicationId)
                .OrderBy(x => x.ScheduledDate)
                .ThenBy(x => x.StartTime)
                .ToListAsync();

            var jobs = await _context.JobPostings
                .AsNoTracking()
                .ToDictionaryAsync(j => j.Id);

            return interviews.Select(x =>
            {
                JobPosting? job = null;
                if (x.JobApplication != null)
                    jobs.TryGetValue(x.JobApplication.JobPostingId, out job);
                return MapToDto(x, job);
            }).ToList();
        }

        public async Task<bool> HasConflictAsync(
            int jobApplicationId,
            string interviewerId,
            DateTime scheduledDate,
            TimeSpan startTime,
            TimeSpan endTime,
            int? excludeInterviewId = null)
        {
            if (startTime >= endTime)
                throw new ArgumentException("End time must be after start time.");

            var query = _context.Interviews
                .Where(x =>
                    x.ScheduledDate.Date == scheduledDate.Date &&
                    x.Status != "Cancelled");

            if (excludeInterviewId.HasValue)
            {
                query = query.Where(x => x.Id != excludeInterviewId.Value);
            }

            return await query.AnyAsync(x =>
                (x.InterviewerId == interviewerId ||
                 x.JobApplicationId == jobApplicationId) &&
                startTime < x.EndTime &&
                endTime > x.StartTime);
        }

        public async Task<InterviewDto> ScheduleAsync(CreateInterviewDto dto)
        {
            ValidateInterviewTime(dto.StartTime, dto.EndTime);

            var hasConflict = await HasConflictAsync(
                dto.JobApplicationId,
                dto.InterviewerId,
                dto.ScheduledDate,
                dto.StartTime,
                dto.EndTime);

            if (hasConflict)
                throw new InvalidOperationException("Interview scheduling conflict detected.");

            var interview = new Interview
            {
                JobApplicationId = dto.JobApplicationId,
                InterviewerId = dto.InterviewerId,
                ScheduledDate = dto.ScheduledDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Mode = dto.Mode,
                MeetingLinkOrLocation = dto.MeetingLinkOrLocation,
                Notes = dto.Notes,
                Status = "Scheduled",
                CreatedAt = DateTime.UtcNow
            };

            _context.Interviews.Add(interview);

            var app = await _context.JobApplications
                .Include(a => a.CandidateProfile)
                .FirstOrDefaultAsync(a => a.Id == dto.JobApplicationId);

            if (app != null)
            {
                app.CurrentStage = ApplicationStage.InterviewScheduled;
                app.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            var job = await GetJobAsync(app?.JobPostingId);
            var jobTitle = job?.Title ?? (app != null ? $"Job #{app.JobPostingId}" : "the position");
            if (_notificationService != null && app?.CandidateProfile != null && !string.IsNullOrWhiteSpace(app.CandidateProfile.UserId))
            {
                _notificationService.Create(
                    app.CandidateProfile.UserId,
                    $"Your interview for {jobTitle} has been scheduled on {dto.ScheduledDate:MMM d, yyyy} at {dto.StartTime:hh\\:mm}.");
            }

            return (await GetByIdAsync(interview.Id)) ?? MapToDto(interview, job);
        }

        public async Task<bool> CancelAsync(int id)
        {
            var interview = await _context.Interviews
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (interview == null)
                return false;

            interview.Status = "Cancelled";
            await _context.SaveChangesAsync();

            if (_notificationService != null &&
                interview.JobApplication?.CandidateProfile != null &&
                !string.IsNullOrWhiteSpace(interview.JobApplication.CandidateProfile.UserId))
            {
                var jobTitle = await GetJobTitleAsync(interview.JobApplication.JobPostingId);
                _notificationService.Create(
                    interview.JobApplication.CandidateProfile.UserId,
                    $"Your interview for {jobTitle} scheduled on {interview.ScheduledDate:MMM d, yyyy} has been cancelled.");
            }

            return true;
        }

        public async Task<bool> RescheduleAsync(int id, CreateInterviewDto dto)
        {
            ValidateInterviewTime(dto.StartTime, dto.EndTime);

            var interview = await _context.Interviews
                .Include(x => x.JobApplication)
                    .ThenInclude(a => a!.CandidateProfile)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (interview == null)
                return false;

            var hasConflict = await HasConflictAsync(
                dto.JobApplicationId,
                dto.InterviewerId,
                dto.ScheduledDate,
                dto.StartTime,
                dto.EndTime,
                id);

            if (hasConflict)
                throw new InvalidOperationException("Interview scheduling conflict detected.");

            interview.JobApplicationId = dto.JobApplicationId;
            interview.InterviewerId = dto.InterviewerId;
            interview.ScheduledDate = dto.ScheduledDate;
            interview.StartTime = dto.StartTime;
            interview.EndTime = dto.EndTime;
            interview.Mode = dto.Mode;
            interview.MeetingLinkOrLocation = dto.MeetingLinkOrLocation;
            interview.Notes = dto.Notes;
            interview.Status = "Scheduled";

            if (interview.JobApplication != null)
            {
                interview.JobApplication.CurrentStage = ApplicationStage.InterviewScheduled;
                interview.JobApplication.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            if (_notificationService != null &&
                interview.JobApplication?.CandidateProfile != null &&
                !string.IsNullOrWhiteSpace(interview.JobApplication.CandidateProfile.UserId))
            {
                var jobTitle = await GetJobTitleAsync(interview.JobApplication.JobPostingId);
                _notificationService.Create(
                    interview.JobApplication.CandidateProfile.UserId,
                    $"Your interview for {jobTitle} has been rescheduled to {dto.ScheduledDate:MMM d, yyyy} at {dto.StartTime:hh\\:mm}.");
            }

            return true;
        }

        private async Task<JobPosting?> GetJobAsync(int? jobPostingId)
        {
            if (!jobPostingId.HasValue)
                return null;

            return await _context.JobPostings
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == jobPostingId.Value);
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

        private static void ValidateInterviewTime(TimeSpan startTime, TimeSpan endTime)
        {
            if (startTime >= endTime)
                throw new ArgumentException("End time must be after start time.");
        }

        private static InterviewDto MapToDto(Interview interview, JobPosting? job)
        {
            var skillMap = SkillCatalog.GetNameMap();
            var skills = interview.JobApplication?.CandidateProfile?.Skills?
                .Where(s => skillMap.ContainsKey(s.SkillId))
                .Select(s => skillMap[s.SkillId])
                .Distinct(StringComparer.OrdinalIgnoreCase) ?? Enumerable.Empty<string>();

            return new InterviewDto
            {
                Id = interview.Id,
                JobApplicationId = interview.JobApplicationId,
                JobPostingId = job?.Id ?? interview.JobApplication?.JobPostingId ?? 0,
                CandidateName = interview.JobApplication?.CandidateProfile?.User?.FullName ?? string.Empty,
                JobTitle = job?.Title ?? $"Job #{interview.JobApplication?.JobPostingId ?? 0}",
                DepartmentName = job != null ? DepartmentCatalog.GetName(job.DepartmentId) : string.Empty,
                Location = job?.Location ?? string.Empty,
                JobType = job != null ? JobTypeCatalog.GetDisplayName(job.JobType) : string.Empty,
                Skills = string.Join(", ", skills),
                InterviewerId = interview.InterviewerId,
                ScheduledDate = interview.ScheduledDate,
                StartTime = interview.StartTime,
                EndTime = interview.EndTime,
                Mode = interview.Mode,
                MeetingLinkOrLocation = interview.MeetingLinkOrLocation,
                Status = interview.Status,
                Notes = interview.Notes
            };
        }
    }
}
