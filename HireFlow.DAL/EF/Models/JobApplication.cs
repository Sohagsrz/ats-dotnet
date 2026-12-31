using HireFlow.Common.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace HireFlow.DAL.EF.Models
{
    public class JobApplication
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int JobPostingId { get; set; }

        [Required]
        public int CandidateProfileId { get; set; }

        public CandidateProfile CandidateProfile { get; set; } = null!;

        [Required]
        public CandidateApplicationStatus SubmissionStatus { get; set; } = CandidateApplicationStatus.Incomplete;

        public ApplicationStage? CurrentStage { get; set; }

        [StringLength(2000)]
        public string? ApplicationStatement { get; set; }

        [StringLength(500)]
        public string? ResumeFilePath { get; set; }

        [StringLength(255)]
        public string? ResumeFileName { get; set; }

        [StringLength(1000)]
        public string? RecruiterNotes { get; set; }

        public DateTime? AppliedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
