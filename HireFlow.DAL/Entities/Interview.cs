namespace HireFlow.DAL.Entities;

public class Interview
{
    public int Id { get; set; }
    public int JobApplicationId { get; set; }
    public string InterviewerId { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Mode { get; set; } = string.Empty;
    public string? MeetingLinkOrLocation { get; set; }
    public string Status { get; set; } = "Scheduled";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}