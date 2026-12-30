using System;

namespace HireFlow.DAL.EF.Models
{
    public class Interview
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public JobApplication? JobApplication { get; set; }
        public string InterviewerId { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Mode { get; set; } = "Online";
        public string? MeetingLinkOrLocation { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
