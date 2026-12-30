using HireFlow.Common.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.Common.DTOs
{
    public class CandidateProfileFinalDTO
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [PastDate]
        public DateTime? BirthDate { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Range(0, 30)]
        public int? ExperienceYears { get; set; }

        [Required]
        public string ProfilePhotoPath { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<CandidateProjectDTO> Projects { get; set; } = new List<CandidateProjectDTO>();

        [Required]
        [MinLength(1)]
        public List<int> SelectedSkillIds { get; set; } = new List<int>();

        [Required]
        [MinLength(1)]
        public List<CandidateEducationDTO> Education { get; set; } = new List<CandidateEducationDTO>();

        public string? PortfolioUrl { get; set; }

        public string? LinkedInUrl { get; set; }

        public List<CandidateLinkDTO> OtherLinks { get; set; } = new List<CandidateLinkDTO>();

        public List<CandidateCertificationDTO> Certifications { get; set; } = new List<CandidateCertificationDTO>();

        public List<CandidateActivityDTO> Activities { get; set; } = new List<CandidateActivityDTO>();

        public bool HasAnyLink()
        {
            return !string.IsNullOrWhiteSpace(PortfolioUrl)
                || !string.IsNullOrWhiteSpace(LinkedInUrl)
                || OtherLinks.Count > 0;
        }

        public static CandidateProfileFinalDTO FromReadDto(CandidateProfileReadDTO dto)
        {
            return new CandidateProfileFinalDTO
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                BirthDate = dto.BirthDate,
                Address = dto.Address,
                ExperienceYears = dto.ExperienceYears,
                ProfilePhotoPath = dto.ProfilePhotoPath,
                Projects = dto.Projects ?? new List<CandidateProjectDTO>(),
                SelectedSkillIds = dto.SelectedSkillIds ?? new List<int>(),
                Education = dto.Education ?? new List<CandidateEducationDTO>(),
                PortfolioUrl = dto.PortfolioUrl,
                LinkedInUrl = dto.LinkedInUrl,
                OtherLinks = dto.OtherLinks ?? new List<CandidateLinkDTO>(),
                Certifications = dto.Certifications ?? new List<CandidateCertificationDTO>(),
                Activities = dto.Activities ?? new List<CandidateActivityDTO>()
            };
        }
    }

    public class ProfileSummaryResultDTO
    {
        public bool Success { get; set; }
        public bool IsIncomplete { get; set; }
        public string? Summary { get; set; }
        public string? Message { get; set; }
    }

    public class SkillFitSectionDTO
    {
        public List<string> GoodFitPoints { get; set; } = new List<string>();
        public List<string> GapPoints { get; set; } = new List<string>();
        public List<string> ImprovementPoints { get; set; } = new List<string>();
    }

    public class SkillFitAnalysisReadDTO
    {
        public int FitPercentage { get; set; }
        public SkillFitSectionDTO Profile { get; set; } = new SkillFitSectionDTO();
        public SkillFitSectionDTO CoverLetter { get; set; } = new SkillFitSectionDTO();
        public SkillFitSectionDTO Cv { get; set; } = new SkillFitSectionDTO();
    }
}
