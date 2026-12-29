using System.ComponentModel.DataAnnotations;
using HireFlow.Common.Enums;

namespace HireFlow.Common.DTO.JobPosting;

public class CreateJobPosting
{
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    public string Requirements { get; set; } = string.Empty;
    public int DepartmentId { get; set; } = 1;
    public int RecruiterId { get; set; } = 1;
    public int? HiringManagerId { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; } = string.Empty;

    public JobType JobType { get; set; } = JobType.FullTime;
    public DateTime? Deadline { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Active;
    public List<int> RequiredSkillIds { get; set; } = new();
}
