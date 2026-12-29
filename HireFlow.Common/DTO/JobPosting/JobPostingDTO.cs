using HireFlow.Common.Enums;

namespace HireFlow.Common.DTO.JobPosting;

public class JobPostingDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public int RecruiterId { get; set; }
    public int? HiringManagerId { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string Location { get; set; } = string.Empty;
    public JobType JobType { get; set; }
    public DateTime? Deadline { get; set; }
    public JobStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<int> RequiredSkillIds { get; set; } = new();
}
