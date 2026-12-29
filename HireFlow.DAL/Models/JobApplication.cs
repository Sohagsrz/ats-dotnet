using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.Models;

public class JobApplication
{
    [Key]
    public int Id { get; set; }
    public int JobPostingId { get; set; }

    [Required]
    public string ApplicantName { get; set; } = string.Empty;

    [Required]
    public string ApplicantEmail { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }
    public string Skills { get; set; } = string.Empty;
    public string Education { get; set; } = string.Empty;
    public string ResumeFileName { get; set; } = "resume.txt";
    public string ResumeText { get; set; } = string.Empty;
    public int Stage { get; set; } = 0; // 0=Applied, 1=Screening, 2=Shortlisted, 3=Rejected
    public int MatchPercentage { get; set; }
    public string ScreeningNotes { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}
