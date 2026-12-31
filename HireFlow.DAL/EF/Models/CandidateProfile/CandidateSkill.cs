using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class CandidateSkill
    {
        public int CandidateProfileId { get; set; }
        public CandidateProfile CandidateProfile { get; set; } = null!;

        [Display(Name = "Skill")]
        public int SkillId { get; set; }
    }
}
