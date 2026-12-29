using HireFlow.Common.Validation;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class JobApplicationSendDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid job posting.")]
        public int JobPostingId { get; set; }

        [Display(Name = "Why do you want to apply for this role, and what makes you a good fit?")]
        [Required(ErrorMessage = "Explain why you are applying and what makes you a good fit.")]
        [WordCount(50, 120, ErrorMessage = "Your answer must contain 50 to 120 words.")]
        [StringLength(2000, ErrorMessage = "Your answer cannot exceed 2000 characters.")]
        public string ApplicationStatement { get; set; } = string.Empty;

        [Display(Name = "Upload CV (PDF)")]
        [ConfiguredFile("Resume")]
        public IFormFile? ResumeFile { get; set; }
    }
}
