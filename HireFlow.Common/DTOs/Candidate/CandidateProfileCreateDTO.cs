using HireFlow.Common.Validation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class CandidateProfileCreateDTO
    {
        [Display(Name = "Full name")]
        [Required(ErrorMessage = "Enter your full name.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; } = string.Empty;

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
        public List<CandidateLinkDTO> OtherLinks { get; set; } = new List<CandidateLinkDTO>();

        [Display(Name = "Projects")]
        [Required(ErrorMessage = "Add at least one project.")]
        [MinLength(1, ErrorMessage = "Add at least one project.")]
        [MaxLength(3, ErrorMessage = "You can add up to 3 projects.")]
        public List<CandidateProjectDTO> Projects { get; set; } = new List<CandidateProjectDTO>();

        [Display(Name = "Skills")]
        [MaxLength(5, ErrorMessage = "Select up to 5 skills.")]
        public List<int> SelectedSkillIds { get; set; } = new List<int>();

        [Display(Name = "Education")]
        [Required(ErrorMessage = "Add at least one education entry.")]
        [MinLength(1, ErrorMessage = "Add at least one education entry.")]
        [MaxLength(3, ErrorMessage = "You can add up to 3 education entries.")]
        public List<CandidateEducationDTO> Education { get; set; } = new List<CandidateEducationDTO>();

        [Display(Name = "Certifications")]
        public List<CandidateCertificationDTO> Certifications { get; set; } = new List<CandidateCertificationDTO>();

        [Display(Name = "Extracurricular activities")]
        public List<CandidateActivityDTO> Activities { get; set; } = new List<CandidateActivityDTO>();

        [Display(Name = "Upload profile photo")]
        [Required(ErrorMessage = "Upload your profile photo.")]
        [ConfiguredFile("ProfilePhoto")]
        public IFormFile ProfilePhoto { get; set; } = null!;
    }
}
