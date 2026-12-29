namespace HireFlow.Common.DTOs
{
    public class JobRequiredSkillReadDTO
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsMandatory { get; set; }
    }
}
