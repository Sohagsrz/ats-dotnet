using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HireFlow.DAL.Models;

public class JobPosting
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string Requirements { get; set; } = string.Empty;

    public int DepartmentId { get; set; }
    public int RecruiterId { get; set; }
    public int? HiringManagerId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? SalaryMin { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? SalaryMax { get; set; }

    [Required]
    public string Location { get; set; } = string.Empty;

    public int JobType { get; set; }
    public DateTime? Deadline { get; set; }
    public int Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<JobRequiredSkill> RequiredSkills { get; set; } = new();
    public List<JobApplication> Applications { get; set; } = new();
}
