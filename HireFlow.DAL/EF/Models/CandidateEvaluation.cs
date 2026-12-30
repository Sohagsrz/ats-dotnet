using System;

namespace HireFlow.DAL.EF.Models
{
    public class CandidateEvaluation
    {
        public int Id { get; set; }
        public int InterviewId { get; set; }
        public Interview? Interview { get; set; }
        public string EvaluatorId { get; set; } = string.Empty;
        public int TechnicalScore { get; set; }
        public int CommunicationScore { get; set; }
        public int ProblemSolvingScore { get; set; }
        public int CulturalFitScore { get; set; }
        public double OverallScore { get; set; }
        public string? Comments { get; set; }
        public string Recommendation { get; set; } = string.Empty;
        public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;
    }
}
