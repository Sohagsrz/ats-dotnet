using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.Models;

public class JobRequiredSkill
{
    [Key]
    public int Id { get; set; }
    public int JobPostingId { get; set; }
    public int SkillId { get; set; }
    public bool IsMandatory { get; set; } = true;
}
