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
        public List<CandidateProject> Projects { get; set; } = new List<CandidateProject>();

        [Display(Name = "Skills")]
        [MaxLength(5, ErrorMessage = "Select up to 5 skills.")]
        public List<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();

        [Display(Name = "Education")]
        [Required]
        [MaxLength(3, ErrorMessage = "You can add up to 3 education entries.")]
        public List<CandidateEducation> Education { get; set; } = new List<CandidateEducation>();

        [Display(Name = "Certifications")]
        public List<CandidateCertification> Certifications { get; set; } = new List<CandidateCertification>();

        [Display(Name = "Extracurricular activities")]
        public List<CandidateActivity> Activities { get; set; } = new List<CandidateActivity>();

        [Display(Name = "Why do you want to apply for this role, and what makes you a good fit?")]
        [Required(ErrorMessage = "Explain why you are applying and what makes you a good fit.")]
        [WordCount(50, 120, ErrorMessage = "Your answer must contain 50 to 120 words.")]
        public string ApplicationStatement { get; set; } = string.Empty;

        [Display(Name = "CV file location")]
        [Required(ErrorMessage = "A CV file location is required.")]
        public string ResumeFilePath { get; set; } = string.Empty;

        [Display(Name = "CV file name")]
        [Required(ErrorMessage = "A CV file name is required.")]
        public string ResumeFileName { get; set; } = string.Empty;

        [Display(Name = "Profile photo")]
        public string? ProfilePhotoPath { get; set; }

        [Display(Name = "Last updated")]
        public DateTime UpdatedAt { get; set; }

    }

    public class CandidateProject
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

        [Display(Name = "Project name")]
        [Required(ErrorMessage = "Enter the project name.")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Project description")]
        [Required(ErrorMessage = "Enter the project description.")]
        public string Description { get; set; } = string.Empty;
    }

    public class CandidateSkill
    {

        public int CandidateProfileId { get; set; }

        [Display(Name = "Skill")]
        public int SkillId { get; set; }
    }

    public class CandidateEducation
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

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

    public class CandidateCertification
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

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

    public class CandidateActivity
    {
        [Key]
        public int Id { get; set; }

        public int CandidateProfileId { get; set; }

        [Display(Name = "Activity description")]
        [Required(ErrorMessage = "Describe the activity.")]
        [WordCount(1, 300, ErrorMessage = "Each activity description can contain up to 300 words.")]
        public string Description { get; set; } = string.Empty;
    }
}
