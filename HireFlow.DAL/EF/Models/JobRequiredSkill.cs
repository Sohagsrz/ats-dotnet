using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class JobRequiredSkill
    {
        [Key]
        public int Id { get; set; }

        public int JobPostingId { get; set; }

        public JobPosting? JobPosting { get; set; }

        public int SkillId { get; set; }

        public bool IsMandatory { get; set; } = true;
    }
}
