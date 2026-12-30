using HireFlow.BLL.Services.Interfaces;
using HireFlow.Common.DTOs.Interview;
using HireFlow.DAL.EF;
using HireFlow.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.BLL.Services.Implementations;

public class InterviewService : IInterviewService
{
    private readonly HireFlowDbContext _context;

    public InterviewService(HireFlowDbContext context)
    {
        _context = context;
    }

    public async Task<InterviewDto?> GetByIdAsync(int id)
    {
        var interview = await _context.Interviews
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (interview == null)
            return null;

        return MapToDto(interview);
    }

    public async Task<List<InterviewDto>> GetAllAsync()
    {
        var interviews = await _context.Interviews
            .AsNoTracking()
            .ToListAsync();

        return interviews.Select(MapToDto).ToList();
    }

    public async Task<List<InterviewDto>> GetByJobApplicationAsync(
        int jobApplicationId)
    {
        var interviews = await _context.Interviews
            .AsNoTracking()
            .Where(x => x.JobApplicationId == jobApplicationId)
            .ToListAsync();

        return interviews.Select(MapToDto).ToList();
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
            query = query.Where(
                x => x.Id != excludeInterviewId.Value);
        }

        return await query.AnyAsync(x =>
            (x.InterviewerId == interviewerId ||
             x.JobApplicationId == jobApplicationId)
            &&
            startTime < x.EndTime &&
            endTime > x.StartTime);
    }

    public async Task<InterviewDto> ScheduleAsync(
        CreateInterviewDto dto)
    {
        ValidateInterviewTime(dto.StartTime, dto.EndTime);

        var hasConflict = await HasConflictAsync(
            dto.JobApplicationId,
            dto.InterviewerId,
            dto.ScheduledDate,
            dto.StartTime,
            dto.EndTime);

        if (hasConflict)
            throw new InvalidOperationException(
                "Interview scheduling conflict detected.");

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

        await _context.SaveChangesAsync();

        return MapToDto(interview);
    }

    public async Task<bool> CancelAsync(int id)
    {
        var interview = await _context.Interviews
            .FirstOrDefaultAsync(x => x.Id == id);

        if (interview == null)
            return false;

        interview.Status = "Cancelled";

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RescheduleAsync(
        int id,
        CreateInterviewDto dto)
    {
        ValidateInterviewTime(dto.StartTime, dto.EndTime);

        var interview = await _context.Interviews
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
            throw new InvalidOperationException(
                "Interview scheduling conflict detected.");

        interview.JobApplicationId = dto.JobApplicationId;
        interview.InterviewerId = dto.InterviewerId;
        interview.ScheduledDate = dto.ScheduledDate;
        interview.StartTime = dto.StartTime;
        interview.EndTime = dto.EndTime;
        interview.Mode = dto.Mode;
        interview.MeetingLinkOrLocation = dto.MeetingLinkOrLocation;
        interview.Notes = dto.Notes;
        interview.Status = "Scheduled";

        await _context.SaveChangesAsync();

        return true;
    }

    private static void ValidateInterviewTime(
        TimeSpan startTime,
        TimeSpan endTime)
    {
        if (startTime >= endTime)
        {
            throw new ArgumentException(
                "End time must be after start time.");
        }
    }

    private static InterviewDto MapToDto(Interview interview)
    {
        return new InterviewDto
        {
            Id = interview.Id,
            JobApplicationId = interview.JobApplicationId,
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