namespace HireFlow.DAL.Entities;

public class CandidateDecision
{
    public int Id { get; set; }

    public int JobApplicationId { get; set; }

    public string Decision { get; set; } = string.Empty;

    public string? Remarks { get; set; }

    public string DecisionBy { get; set; } = string.Empty;

    public DateTime DecisionDate { get; set; } = DateTime.UtcNow;
}