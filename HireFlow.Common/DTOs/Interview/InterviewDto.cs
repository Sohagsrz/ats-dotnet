using System;

namespace HireFlow.Common.DTOs
{
    public class InterviewDto
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public int JobPostingId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string InterviewerId { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Mode { get; set; } = string.Empty;
        public string? MeetingLinkOrLocation { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
