using System.Collections.Generic;

namespace HireFlow.Common.DTOs
{
    public class SkillGapReadDTO
    {
        public int JobPostingId { get; set; }
        public bool HasCandidateProfile { get; set; }
        public int MatchPercentage { get; set; }
        public List<JobRequiredSkillReadDTO> MatchedSkills { get; set; } = new List<JobRequiredSkillReadDTO>();
        public List<JobRequiredSkillReadDTO> MissingSkills { get; set; } = new List<JobRequiredSkillReadDTO>();
    }
}
