using System;

namespace HireFlow.Common.DTOs
{
    public class JobOfferDto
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
        public decimal OfferedSalary { get; set; }
        public DateTime JoiningDate { get; set; }
        public string? OfferTerms { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? SentAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}
