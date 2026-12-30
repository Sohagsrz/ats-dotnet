using System;
using System.Collections.Generic;

namespace HireFlow.Common.DTOs
{
    public class CandidateProfileReadDTO
    {
        public int? Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public DateTime? BirthDate { get; set; }

        public string Address { get; set; } = string.Empty;

        public int? ExperienceYears { get; set; }

        public string? PortfolioUrl { get; set; }

        public string? LinkedInUrl { get; set; }

        public List<CandidateLinkDTO> OtherLinks { get; set; } = new List<CandidateLinkDTO>();

        public List<CandidateProjectDTO> Projects { get; set; } = new List<CandidateProjectDTO>();

        public List<int> SelectedSkillIds { get; set; } = new List<int>();

        public List<CandidateEducationDTO> Education { get; set; } = new List<CandidateEducationDTO>();

        public List<CandidateCertificationDTO> Certifications { get; set; } = new List<CandidateCertificationDTO>();

        public List<CandidateActivityDTO> Activities { get; set; } = new List<CandidateActivityDTO>();

        public string ProfilePhotoPath { get; set; } = string.Empty;

        public string? ProfileSummary { get; set; }

        public bool IsSummaryGenerated { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
