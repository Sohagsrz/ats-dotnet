namespace HireFlow.Common.DTOs
{
    public class CreateCandidateEvaluationDto
    {
        public int InterviewId { get; set; }
        public string EvaluatorId { get; set; } = string.Empty;
        public int TechnicalScore { get; set; }
        public int CommunicationScore { get; set; }
        public int ProblemSolvingScore { get; set; }
        public int CulturalFitScore { get; set; }
        public string? Comments { get; set; }
    }
}
