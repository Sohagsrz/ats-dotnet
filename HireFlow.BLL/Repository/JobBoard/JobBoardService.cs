using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HireFlow.BLL.Repository.JobBoard
{
    public class JobBoardService : IJobBoardService
    {
        private readonly AppDbContext dbContext;

        private static readonly List<DepartmentReadDTO> Departments = new List<DepartmentReadDTO>
        {
            new DepartmentReadDTO { Id = 1, Name = "Software Engineering", Description = "Backend and platform engineering" },
            new DepartmentReadDTO { Id = 2, Name = "Product & Web", Description = "Full-stack and frontend product development" },
            new DepartmentReadDTO { Id = 3, Name = "Data & Cloud", Description = "Cloud infrastructure and data systems" }
        };

        private static readonly List<SkillReadDTO> Skills = new List<SkillReadDTO>
        {
            new SkillReadDTO { Id = 1, Name = "C#", Category = "Backend" },
            new SkillReadDTO { Id = 2, Name = "ASP.NET Core", Category = "Backend" },
            new SkillReadDTO { Id = 3, Name = "SQL Server", Category = "Database" },
            new SkillReadDTO { Id = 4, Name = "Entity Framework Core", Category = "Database" },
            new SkillReadDTO { Id = 5, Name = "JavaScript", Category = "Frontend" },
            new SkillReadDTO { Id = 6, Name = "React", Category = "Frontend" }
        };

        public JobBoardService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<DepartmentReadDTO> GetDepartments() => Departments;

        public List<SkillReadDTO> GetSkills() => Skills;

        public JobPostingReadDTO? GetById(int id)
        {
            var job = this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .FirstOrDefault(j => j.Id == id);

            return job == null ? null : MapToReadDto(job);
        }

        public List<JobPostingReadDTO> Browse(string? search, int? departmentId, string? location, string? jobType, int? skillId)
        {
            var query = this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .Where(j => j.Status == (int)JobStatus.Active)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(j =>
                    j.Title.Contains(search) ||
                    j.Description.Contains(search));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(j => j.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(location))
                query = query.Where(j => j.Location == location);

            if (!string.IsNullOrWhiteSpace(jobType))
            {
                var mappedType = ParseJobType(jobType);
                if (mappedType.HasValue)
                    query = query.Where(j => j.JobType == (int)mappedType.Value);
            }

            if (skillId.HasValue && skillId.Value > 0)
                query = query.Where(j => j.RequiredSkills.Any(s => s.SkillId == skillId.Value));

            return query
                .OrderByDescending(j => j.CreatedAt)
                .ToList()
                .Select(MapToReadDto)
                .ToList();
        }

        public SkillGapReadDTO? GetSkillGap(int jobPostingId, string userId)
        {
            var job = GetById(jobPostingId);
            if (job == null)
                return null;

            var profile = this.dbContext.CandidateProfiles
                .Include(x => x.Skills)
                .FirstOrDefault(x => x.UserId == userId);

            if (profile == null)
            {
                return new SkillGapReadDTO
                {
                    JobPostingId = jobPostingId,
                    HasCandidateProfile = false,
                    MissingSkills = job.RequiredSkills
                };
            }

            var candidateSkillIds = profile.Skills.Select(x => x.SkillId).ToHashSet();
            var matched = job.RequiredSkills.Where(x => candidateSkillIds.Contains(x.SkillId)).ToList();
            var missing = job.RequiredSkills.Where(x => !candidateSkillIds.Contains(x.SkillId)).ToList();
            var percentage = job.RequiredSkills.Count == 0
                ? 100
                : (int)Math.Round(matched.Count * 100.0 / job.RequiredSkills.Count);

            return new SkillGapReadDTO
            {
                JobPostingId = jobPostingId,
                HasCandidateProfile = true,
                MatchPercentage = percentage,
                MatchedSkills = matched,
                MissingSkills = missing
            };
        }

        private static JobPostingReadDTO MapToReadDto(JobPosting job)
        {
            var dept = Departments.FirstOrDefault(d => d.Id == job.DepartmentId);
            var requiredSkills = job.RequiredSkills.Select(rs =>
            {
                var skill = Skills.FirstOrDefault(s => s.Id == rs.SkillId);
                return new JobRequiredSkillReadDTO
                {
                    SkillId = rs.SkillId,
                    SkillName = skill?.Name ?? $"Skill #{rs.SkillId}",
                    Category = skill?.Category ?? "General",
                    IsMandatory = rs.IsMandatory
                };
            }).ToList();

            return new JobPostingReadDTO
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Requirements = job.Requirements,
                DepartmentId = job.DepartmentId,
                DepartmentName = dept?.Name ?? "General",
                Location = job.Location,
                JobType = FormatJobType(job.JobType),
                SalaryMin = job.SalaryMin ?? 0,
                SalaryMax = job.SalaryMax ?? 0,
                Deadline = job.Deadline ?? job.CreatedAt.AddDays(30),
                Status = FormatJobStatus(job.Status),
                CreatedAt = job.CreatedAt,
                RequiredSkills = requiredSkills
            };
        }

        private static string FormatJobStatus(int status) => status switch
        {
            (int)JobStatus.Draft => "Draft",
            (int)JobStatus.Active => "Active",
            (int)JobStatus.Closed => "Closed",
            (int)JobStatus.Archived => "Archived",
            _ => "Active"
        };

        private static string FormatJobType(int jobType) => jobType switch
        {
            (int)JobType.FullTime => "Full-Time",
            (int)JobType.PartTime => "Part-Time",
            (int)JobType.Contract => "Contract",
            (int)JobType.Internship => "Internship",
            (int)JobType.Remote => "Remote",
            _ => "Full-Time"
        };

        private static JobType? ParseJobType(string value)
        {
            var normalized = value.Replace("-", "").Replace(" ", "");
            return Enum.TryParse<JobType>(normalized, true, out var parsed) ? parsed : null;
        }
    }
}
