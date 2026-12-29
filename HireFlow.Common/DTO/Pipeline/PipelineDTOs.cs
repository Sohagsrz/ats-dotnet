using System.ComponentModel.DataAnnotations;
using HireFlow.Common.Enums;

namespace HireFlow.Common.DTO.Pipeline;

public class CreateApplicant
{
    public int JobPostingId { get; set; }

    [Required(ErrorMessage = "Name is required")]
    public string ApplicantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    public string ApplicantEmail { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }
    public string Education { get; set; } = string.Empty;
    public string ResumeFileName { get; set; } = "resume.txt";
    public string ResumeText { get; set; } = string.Empty;
}

public class ApplicantDTO
{
    public int Id { get; set; }
    public int JobPostingId { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantEmail { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public string Skills { get; set; } = string.Empty;
    public string Education { get; set; } = string.Empty;
    public string ResumeFileName { get; set; } = string.Empty;
    public string ResumeText { get; set; } = string.Empty;
    public ApplicationStage Stage { get; set; }
    public int MatchPercentage { get; set; }
    public string ScreeningNotes { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
}

public class UpdateStageDTO
{
    public ApplicationStage NewStage { get; set; }
    public string ScreeningNotes { get; set; } = string.Empty;
}

public class DashboardDTO
{
    public int ActiveJobsCount { get; set; }
    public int NewApplicationsCount { get; set; }
    public int PendingScreeningCount { get; set; }
    public int ShortlistedCount { get; set; }
}
