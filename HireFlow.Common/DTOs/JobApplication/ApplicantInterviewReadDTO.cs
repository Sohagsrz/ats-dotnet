using System;

namespace HireFlow.Common.DTOs
{
    public class ApplicantInterviewReadDTO
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public string InterviewerName { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Mode { get; set; } = string.Empty;
        public string MeetingLinkOrLocation { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
