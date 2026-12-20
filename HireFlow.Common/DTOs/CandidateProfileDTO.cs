using HireFlow.Common.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class CandidateProfileDTO
    {

        [Display(Name = "Phone number")]
        [Required(ErrorMessage = "Enter your phone number.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Date of birth")]
        [Required(ErrorMessage = "Enter your date of birth.")]
        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Address")]
        [Required(ErrorMessage = "Enter your address.")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Years of experience")]
        [Required(ErrorMessage = "Enter your years of experience, including 0.")]
        [Range(0, 30, ErrorMessage = "Experience must be between 0 and 30 years.")]
        public int? ExperienceYears { get; set; }

        [Display(Name = "Projects")]
        [Required(ErrorMessage = "Add at least one project.")]
        [MinLength(1, ErrorMessage = "Add at least one project.")]
        [MaxLength(3, ErrorMessage = "You can add up to 3 projects.")]
        public List<CandidateProjectDTO> Projects { get; set; } = new List<CandidateProjectDTO>();

        [Display(Name = "Skills")]
        [MaxLength(5, ErrorMessage = "Select up to 5 skills.")]
        public List<CandidateSkillDTO> Skills { get; set; } = new List<CandidateSkillDTO>();

        [Display(Name = "Education")]
        [Required]
        [MaxLength(3, ErrorMessage = "You can add up to 3 education entries.")]
        public List<CandidateEducationDTO> Education { get; set; } = new List<CandidateEducationDTO>();

        [Display(Name = "Certifications")]
        public List<CandidateCertificationDTO> Certifications { get; set; } = new List<CandidateCertificationDTO>();

        [Display(Name = "Extracurricular activities")]
        public List<CandidateActivityDTO> Activities { get; set; } = new List<CandidateActivityDTO>();

        [Display(Name = "Why do you want to apply for this role, and what makes you a good fit?")]
        [Required(ErrorMessage = "Explain why you are applying and what makes you a good fit.")]
        [WordCount(50, 120, ErrorMessage = "Your answer must contain 50 to 120 words.")]
        public string ApplicationStatement { get; set; } = string.Empty;

    }

    public class CandidateProjectDTO
    {


        [Display(Name = "Project name")]
        [Required(ErrorMessage = "Enter the project name.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Project description")]
        [Required(ErrorMessage = "Enter the project description.")]
        public string Description { get; set; } = string.Empty;
    }

    public class CandidateSkillDTO
    {

        [Display(Name = "Skill")]
        [Range(1, int.MaxValue)]
        public int SkillId { get; set; }
    }

    public class CandidateEducationDTO
    {


        [Display(Name = "Degree name")]
        [Required(ErrorMessage = "Enter the degree name.")]
        public string DegreeName { get; set; } = string.Empty;

        [Display(Name = "Institution")]
        [Required(ErrorMessage = "Enter the institution name.")]
        public string Institution { get; set; } = string.Empty;

        [Display(Name = "Result")]
        [Required(ErrorMessage = "Enter your result.")]
        public string Result { get; set; } = string.Empty;

        [Display(Name = "Passing year")]
        [Required(ErrorMessage = "Enter your passing year.")]
        public int? PassingYear { get; set; }

        [Display(Name = "Duration")]
        [Required(ErrorMessage = "Enter the duration of the program.")]
        public string Duration { get; set; } = string.Empty;
    }

    public class CandidateCertificationDTO
    {


        [Display(Name = "Certification name")]
        [Required(ErrorMessage = "Enter the certification name.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Certification provider")]
        [Required(ErrorMessage = "Enter the certification provider.")]
        public string Provider { get; set; } = string.Empty;

        [Display(Name = "Verification link")]
        [Url(ErrorMessage = "Enter a valid verification URL.")]
        public string? VerificationLink { get; set; }
    }

    public class CandidateActivityDTO
    {


        [Display(Name = "Activity description")]
        [Required(ErrorMessage = "Describe the activity.")]
        [WordCount(1, 300, ErrorMessage = "Each activity description can contain up to 300 words.")]
        public string Description { get; set; } = string.Empty;
    }
}

