using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class CandidateEducation
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

        [Display(Name = "Degree name")]
        [Required(ErrorMessage = "Enter the degree name.")]
        [StringLength(100, ErrorMessage = "Degree name cannot exceed 100 characters.")]
        public string DegreeName { get; set; } = string.Empty;

        [Display(Name = "Institution")]
        [Required(ErrorMessage = "Enter the institution name.")]
        [StringLength(150, ErrorMessage = "Institution name cannot exceed 150 characters.")]
        public string Institution { get; set; } = string.Empty;

        [Display(Name = "Result")]
        [Required(ErrorMessage = "Enter your result.")]
        [StringLength(50, ErrorMessage = "Result cannot exceed 50 characters.")]
        public string Result { get; set; } = string.Empty;

        [Display(Name = "Passing year")]
        [Required(ErrorMessage = "Enter your passing year.")]
        [Range(1950, 2035, ErrorMessage = "Enter a valid passing year.")]
        public int? PassingYear { get; set; }

        [Display(Name = "Duration")]
        [Required(ErrorMessage = "Enter the duration of the program.")]
        [StringLength(50, ErrorMessage = "Duration cannot exceed 50 characters.")]
        public string Duration { get; set; } = string.Empty;
    }
}
