using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HireFlow.BLL.Repository.Candidate
{
    public class JobBoardService : IJobBoardService
    {
        private readonly AppDbContext dbContext;

        private static readonly List<SkillReadDTO> Skills = SkillCatalog.GetAll();

        public JobBoardService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<DepartmentReadDTO> GetDepartments() => DepartmentCatalog.GetAll();

        public List<SelectOptionDTO> GetLocations() => LocationCatalog.GetAll();

        public List<SelectOptionDTO> GetJobTypes() => JobTypeCatalog.GetOptions(valueAsName: true);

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
                var mappedType = JobTypeCatalog.Parse(jobType);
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
            var dept = DepartmentCatalog.GetById(job.DepartmentId);
            var requiredSkills = job.RequiredSkills.Select(rs =>
            {
                var skill = SkillCatalog.GetById(rs.SkillId);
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
                DepartmentName = dept?.Name ?? DepartmentCatalog.GetName(job.DepartmentId),
                Location = job.Location,
                JobType = JobTypeCatalog.GetDisplayName(job.JobType),
                SalaryMin = job.SalaryMin ?? 0,
                SalaryMax = job.SalaryMax ?? 0,
                Deadline = job.Deadline ?? job.CreatedAt.AddDays(30),
                Status = JobStatusCatalog.GetDisplayName(job.Status),
                CreatedAt = job.CreatedAt,
                RequiredSkills = requiredSkills
            };
        }
    }
}
