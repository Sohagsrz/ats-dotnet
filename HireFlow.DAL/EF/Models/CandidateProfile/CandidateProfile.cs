using HireFlow.Common.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class CandidateProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        [Display(Name = "Phone number")]
        [Required(ErrorMessage = "Enter your phone number.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters.")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Date of birth")]
        [Required(ErrorMessage = "Enter your date of birth.")]
        [DataType(DataType.Date)]
        [PastDate(ErrorMessage = "Date of birth must be in the past.")]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "Enter your address.")]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Years of experience")]
        [Required(ErrorMessage = "Enter your years of experience, including 0.")]
        [Range(0, 30, ErrorMessage = "Experience must be between 0 and 30 years.")]
        public int? ExperienceYears { get; set; }

        [Display(Name = "Projects")]
        [Required(ErrorMessage = "Add at least one project.")]
        [MinLength(1, ErrorMessage = "Add at least one project.")]
        [MaxLength(3, ErrorMessage = "You can add up to 3 projects.")]
        public List<CandidateProject> Projects { get; set; } = new List<CandidateProject>();

        [Display(Name = "Skills")]
        [MaxLength(5, ErrorMessage = "Select up to 5 skills.")]
        public List<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();

        [Display(Name = "Education")]
        [Required(ErrorMessage = "Add at least one education entry.")]
        [MinLength(1, ErrorMessage = "Add at least one education entry.")]
        [MaxLength(3, ErrorMessage = "You can add up to 3 education entries.")]
        public List<CandidateEducation> Education { get; set; } = new List<CandidateEducation>();

        [Display(Name = "Certifications")]
        public List<CandidateCertification> Certifications { get; set; } = new List<CandidateCertification>();

        [Display(Name = "Extracurricular activities")]
        public List<CandidateActivity> Activities { get; set; } = new List<CandidateActivity>();

        // System-managed file metadata (populated by your file upload service)
        [Required]
        [StringLength(500)]
        public string ProfilePhotoPath { get; set; } = string.Empty;

        [Display(Name = "Portfolio URL")]
        [Url(ErrorMessage = "Enter a valid portfolio URL.")]
        [StringLength(250, ErrorMessage = "Portfolio URL cannot exceed 250 characters.")]
        public string? PortfolioUrl { get; set; }

        [Display(Name = "LinkedIn URL")]
        [Url(ErrorMessage = "Enter a valid LinkedIn URL.")]
        [StringLength(250, ErrorMessage = "LinkedIn URL cannot exceed 250 characters.")]
        public string? LinkedInUrl { get; set; }

        [Display(Name = "Other links")]
        [MaxLength(4, ErrorMessage = "You can add up to 4 additional links.")]
        public List<CandidateLink> OtherLinks { get; set; } = new List<CandidateLink>();

        [StringLength(200)]
        public string? ProfileSummary { get; set; }

        public DateTime? SummaryGeneratedAt { get; set; }

        [Display(Name = "Last updated")]
        public DateTime UpdatedAt { get; set; }
    }
}
