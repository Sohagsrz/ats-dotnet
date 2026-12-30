using System;

namespace HireFlow.Common.DTOs
{
    public class CreateInterviewDto
    {
        public int JobApplicationId { get; set; }
        public string InterviewerId { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Mode { get; set; } = "Online";
        public string? MeetingLinkOrLocation { get; set; }
        public string? Notes { get; set; }
    }
}
