using System;

namespace HireFlow.Common.DTOs
{
    public class CandidateDecisionDto
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public double? OverallScore { get; set; }
        public string? EvaluationRecommendation { get; set; }
        public string Decision { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public string DecisionBy { get; set; } = string.Empty;
        public DateTime DecisionDate { get; set; }
    }
}
