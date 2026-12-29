using HireFlow.Common.Enums;
using System;

namespace HireFlow.Common.DTOs
{
    public class JobApplicationReadDTO
    {
        public int? Id { get; set; }

        public int JobPostingId { get; set; }

        public int CandidateProfileId { get; set; }

        public CandidateApplicationStatus SubmissionStatus { get; set; }

        public ApplicationStage? CurrentStage { get; set; }

        public string? ApplicationStatement { get; set; }

        public string? ResumeFilePath { get; set; }

        public string? ResumeFileName { get; set; }

        public DateTime? AppliedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
