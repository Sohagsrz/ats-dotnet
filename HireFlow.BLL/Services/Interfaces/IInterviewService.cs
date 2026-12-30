using HireFlow.Common.DTOs.Interview;

namespace HireFlow.BLL.Services.Interfaces;

public interface IInterviewService
{
    Task<InterviewDto?> GetByIdAsync(int id);

    Task<List<InterviewDto>> GetAllAsync();

    Task<List<InterviewDto>> GetByJobApplicationAsync(
        int jobApplicationId);

    Task<bool> HasConflictAsync(
        int jobApplicationId,
        string interviewerId,
        DateTime scheduledDate,
        TimeSpan startTime,
        TimeSpan endTime,
        int? excludeInterviewId = null);

    Task<InterviewDto> ScheduleAsync(
        CreateInterviewDto dto);

    Task<bool> CancelAsync(int id);

    Task<bool> RescheduleAsync(
        int id,
        CreateInterviewDto dto);
}