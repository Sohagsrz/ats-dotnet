using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace HireFlow.DAL.EF.Seed
{
    public static class RecruiterDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobPosting>().HasData(
                new JobPosting
                {
                    Id = 1,
                    Title = "Software Engineer (.NET)",
                    DepartmentId = 1,
                    RecruiterId = 1,
                    HiringManagerId = 2,
                    Location = "Dhaka",
                    JobType = 0, // FullTime
                    SalaryMin = 75000m,
                    SalaryMax = 110000m,
                    Deadline = new DateTime(2027, 2, 15, 0, 0, 0, DateTimeKind.Utc),
                    Status = 1, // Active
                    CreatedAt = new DateTime(2026, 12, 18, 0, 0, 0, DateTimeKind.Utc),
                    Description = "Build and scale high-throughput ASP.NET Core Web APIs for fintech and logistics partners across Bangladesh.",
                    Requirements = "2+ years of experience with C#, ASP.NET Core, Entity Framework Core, and SQL Server. Strong understanding of 3-tier architecture and RESTful API design."
                },
                new JobPosting
                {
                    Id = 2,
                    Title = "Full-Stack Developer (ASP.NET Core & React)",
                    DepartmentId = 2,
                    RecruiterId = 1,
                    HiringManagerId = 2,
                    Location = "Chattogram",
                    JobType = 0, // FullTime
                    SalaryMin = 60000m,
                    SalaryMax = 90000m,
                    Deadline = new DateTime(2027, 2, 28, 0, 0, 0, DateTimeKind.Utc),
                    Status = 1, // Active
                    CreatedAt = new DateTime(2026, 12, 19, 0, 0, 0, DateTimeKind.Utc),
                    Description = "Develop customer-facing portals and internal dashboards connecting React frontends with ASP.NET Core APIs.",
                    Requirements = "1-3 years of experience with ASP.NET Core, modern JavaScript, and React. Experience building responsive web UIs."
                },
                new JobPosting
                {
                    Id = 3,
                    Title = "Junior Backend Engineer (.NET)",
                    DepartmentId = 1,
                    RecruiterId = 1,
                    HiringManagerId = 2,
                    Location = "Dhaka",
                    JobType = 0, // FullTime
                    SalaryMin = 40000m,
                    SalaryMax = 55000m,
                    Deadline = new DateTime(2027, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                    Status = 1, // Active
                    CreatedAt = new DateTime(2026, 12, 22, 0, 0, 0, DateTimeKind.Utc),
                    Description = "Join our Dhaka engineering squad to build internal microservices, write clean EF Core queries, and ship new API endpoints.",
                    Requirements = "B.Sc. in CSE/SE (fresh graduates welcome). Solid fundamentals in C#, ASP.NET Core MVC/API, and relational databases."
                },
                new JobPosting
                {
                    Id = 4,
                    Title = "Software Engineering Intern",
                    DepartmentId = 3,
                    RecruiterId = 1,
                    HiringManagerId = 2,
                    Location = "Remote",
                    JobType = 3, // Internship
                    SalaryMin = 15000m,
                    SalaryMax = 25000m,
                    Deadline = new DateTime(2027, 1, 31, 0, 0, 0, DateTimeKind.Utc),
                    Status = 1, // Active
                    CreatedAt = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc),
                    Description = "3-month paid remote internship working alongside senior engineers on .NET data pipelines and internal tools.",
                    Requirements = "Final-year CSE/SE student or recent graduate familiar with C# and SQL Server."
                }
            );

            modelBuilder.Entity<JobRequiredSkill>().HasData(
                // Job 1
                new JobRequiredSkill { Id = 1, JobPostingId = 1, SkillId = 1, IsMandatory = true },
                new JobRequiredSkill { Id = 2, JobPostingId = 1, SkillId = 2, IsMandatory = true },
                new JobRequiredSkill { Id = 3, JobPostingId = 1, SkillId = 3, IsMandatory = true },
                new JobRequiredSkill { Id = 4, JobPostingId = 1, SkillId = 4, IsMandatory = false },
                // Job 2
                new JobRequiredSkill { Id = 5, JobPostingId = 2, SkillId = 2, IsMandatory = true },
                new JobRequiredSkill { Id = 6, JobPostingId = 2, SkillId = 5, IsMandatory = true },
                new JobRequiredSkill { Id = 7, JobPostingId = 2, SkillId = 6, IsMandatory = true },
                // Job 3
                new JobRequiredSkill { Id = 8, JobPostingId = 3, SkillId = 1, IsMandatory = true },
                new JobRequiredSkill { Id = 9, JobPostingId = 3, SkillId = 2, IsMandatory = true },
                new JobRequiredSkill { Id = 10, JobPostingId = 3, SkillId = 3, IsMandatory = false },
                // Job 4
                new JobRequiredSkill { Id = 11, JobPostingId = 4, SkillId = 1, IsMandatory = true },
                new JobRequiredSkill { Id = 12, JobPostingId = 4, SkillId = 3, IsMandatory = false }
            );
        }
    }
}
