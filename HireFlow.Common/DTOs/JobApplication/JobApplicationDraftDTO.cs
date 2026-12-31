using HireFlow.Common.Validation;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class JobApplicationDraftDTO
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid job posting.")]
        public int JobPostingId { get; set; }

        [Display(Name = "Why do you want to apply for this role, and what makes you a good fit?")]
        [StringLength(2000, ErrorMessage = "Your answer cannot exceed 2000 characters.")]
        public string? ApplicationStatement { get; set; }

        [Display(Name = "Upload CV (PDF)")]
        [ConfiguredFile("Resume")]
        public IFormFile? ResumeFile { get; set; }
    }
}
