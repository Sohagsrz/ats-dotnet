// =============================================================================
// TEMPORARY MOCK / DUMMY DATA — DO NOT RELY ON OR EXTEND THIS FILE
// =============================================================================
// Intended for teammates (Sohag, Nirzor) and AI coding agents:
// - This class is a temporary in-memory placeholder created only so the
//   applicant portal Job Board UI/API can be built and demoed before the real
//   Department, Skill, JobPosting, and JobRequiredSkill tables exist.
// - It is NOT the real database schema, API contract, or source of truth.
// - Do NOT reference, reuse, or modify this file for your own modules.
// - Build your own real EF Core entities, DbSets, migrations, DTOs, and BLL
//   services according to Docs/sohag.md and Docs/nirzor.md.
// - This file will be deleted and swapped for the real EF-backed implementation
//   once those modules are merged (see HireFlow.API/Program.cs DI registration).
// =============================================================================

using HireFlow.Common.DTOs;
using HireFlow.DAL.EF;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HireFlow.BLL.Repository.JobBoard
{
    public class MockJobBoardService : IJobBoardService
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

        private static readonly List<JobPostingReadDTO> Jobs = BuildSeedJobs();

        public MockJobBoardService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<DepartmentReadDTO> GetDepartments() => Departments;

        public List<SkillReadDTO> GetSkills() => Skills;

        public JobPostingReadDTO? GetById(int id) => Jobs.FirstOrDefault(x => x.Id == id);

        public List<JobPostingReadDTO> Browse(string? search, int? departmentId, string? location, string? jobType, int? skillId)
        {
            IEnumerable<JobPostingReadDTO> query = Jobs.Where(x => x.Status == "Active");

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    x.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
                query = query.Where(x => x.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(location))
                query = query.Where(x => string.Equals(x.Location, location, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(jobType))
                query = query.Where(x => string.Equals(x.JobType, jobType, StringComparison.OrdinalIgnoreCase));

            if (skillId.HasValue && skillId.Value > 0)
                query = query.Where(x => x.RequiredSkills.Any(s => s.SkillId == skillId.Value));

            return query.OrderByDescending(x => x.CreatedAt).ToList();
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

        private static List<JobPostingReadDTO> BuildSeedJobs()
        {
            JobRequiredSkillReadDTO Req(int id, bool mandatory)
            {
                var s = Skills.First(x => x.Id == id);
                return new JobRequiredSkillReadDTO { SkillId = s.Id, SkillName = s.Name, Category = s.Category, IsMandatory = mandatory };
            }

            return new List<JobPostingReadDTO>
            {
                new JobPostingReadDTO
                {
                    Id = 1,
                    Title = "Software Engineer (.NET)",
                    DepartmentId = 1,
                    DepartmentName = "Software Engineering",
                    Location = "Dhaka",
                    JobType = "Full-Time",
                    SalaryMin = 75000,
                    SalaryMax = 110000,
                    Deadline = new DateTime(2027, 2, 15),
                    CreatedAt = new DateTime(2026, 12, 18),
                    Description = "Build and scale high-throughput ASP.NET Core Web APIs for fintech and logistics partners across Bangladesh.",
                    Requirements = "2+ years of experience with C#, ASP.NET Core, Entity Framework Core, and SQL Server. Strong understanding of 3-tier architecture and RESTful API design.",
                    RequiredSkills = new List<JobRequiredSkillReadDTO> { Req(1, true), Req(2, true), Req(3, true), Req(4, false) }
                },
                new JobPostingReadDTO
                {
                    Id = 2,
                    Title = "Full-Stack Developer (ASP.NET Core & React)",
                    DepartmentId = 2,
                    DepartmentName = "Product & Web",
                    Location = "Chattogram",
                    JobType = "Full-Time",
                    SalaryMin = 60000,
                    SalaryMax = 90000,
                    Deadline = new DateTime(2027, 2, 28),
                    CreatedAt = new DateTime(2026, 12, 19),
                    Description = "Develop customer-facing portals and internal dashboards connecting React frontends with ASP.NET Core APIs.",
                    Requirements = "1–3 years of experience with ASP.NET Core, modern JavaScript, and React. Experience building responsive Bootstrap UIs.",
                    RequiredSkills = new List<JobRequiredSkillReadDTO> { Req(2, true), Req(5, true), Req(6, true) }
                },
                new JobPostingReadDTO
                {
                    Id = 3,
                    Title = "Junior Backend Engineer (.NET)",
                    DepartmentId = 1,
                    DepartmentName = "Software Engineering",
                    Location = "Dhaka",
                    JobType = "Full-Time",
                    SalaryMin = 40000,
                    SalaryMax = 55000,
                    Deadline = new DateTime(2027, 3, 10),
                    CreatedAt = new DateTime(2026, 12, 22),
                    Description = "Join our Dhaka engineering squad to build internal microservices, write clean EF Core queries, and ship new API endpoints.",
                    Requirements = "B.Sc. in CSE/SE (fresh graduates welcome). Solid fundamentals in C#, ASP.NET Core MVC/API, and relational databases.",
                    RequiredSkills = new List<JobRequiredSkillReadDTO> { Req(1, true), Req(2, true), Req(3, false) }
                },
                new JobPostingReadDTO
                {
                    Id = 4,
                    Title = "Software Engineering Intern",
                    DepartmentId = 3,
                    DepartmentName = "Data & Cloud",
                    Location = "Remote",
                    JobType = "Internship",
                    SalaryMin = 15000,
                    SalaryMax = 25000,
                    Deadline = new DateTime(2027, 1, 31),
                    CreatedAt = new DateTime(2026, 12, 25),
                    Description = "3-month paid remote internship working alongside senior engineers on .NET data pipelines and internal tools.",
                    Requirements = "Final-year CSE/SE student or recent graduate familiar with C# and SQL Server.",
                    RequiredSkills = new List<JobRequiredSkillReadDTO> { Req(1, true), Req(3, false) }
                }
            };
        }
    }
}
