namespace HireFlow.Common.DTOs
{
    public class CreateCandidateDecisionDto
    {
        public int JobApplicationId { get; set; }
        public string Decision { get; set; } = string.Empty;
        public string? Remarks { get; set; }
        public string DecisionBy { get; set; } = string.Empty;
    }
}
