using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class CandidateProject
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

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
