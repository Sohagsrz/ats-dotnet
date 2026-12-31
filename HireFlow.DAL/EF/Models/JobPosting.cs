using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HireFlow.DAL.EF.Models
{
    public class JobPosting
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Requirements { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public int RecruiterId { get; set; }

        public int? HiringManagerId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? SalaryMin { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? SalaryMax { get; set; }

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        public int JobType { get; set; }

        public DateTime? Deadline { get; set; }

        public int Status { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<JobRequiredSkill> RequiredSkills { get; set; } = new List<JobRequiredSkill>();

        public List<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}
