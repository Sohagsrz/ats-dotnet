using System;

namespace HireFlow.Common.DTOs
{
    public class CandidateEvaluationDto
    {
        public int Id { get; set; }
        public int InterviewId { get; set; }
        public int JobApplicationId { get; set; }
        public int JobPostingId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string JobType { get; set; } = string.Empty;
        public string Skills { get; set; } = string.Empty;
        public string EvaluatorId { get; set; } = string.Empty;
        public int TechnicalScore { get; set; }
        public int CommunicationScore { get; set; }
        public int ProblemSolvingScore { get; set; }
        public int CulturalFitScore { get; set; }
        public double OverallScore { get; set; }
        public string? Comments { get; set; }
        public string Recommendation { get; set; } = string.Empty;
        public DateTime EvaluatedAt { get; set; }
    }
}
