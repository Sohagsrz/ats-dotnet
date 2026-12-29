using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class CandidateProjectDTO
    {
        public int Id { get; set; }

        [Display(Name = "Project name")]
        [Required(ErrorMessage = "Enter the project name.")]
        [StringLength(100, ErrorMessage = "Project name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Project description")]
        [Required(ErrorMessage = "Enter the project description.")]
        [StringLength(1000, ErrorMessage = "Project description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;
    }
}
