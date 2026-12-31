using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HireFlow.BLL.Repository.Recruiter
{
    public class JobService : IJobService
    {
        private readonly AppDbContext dbContext;

        public JobService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<JobPosting> GetAll(int? status = null, string? search = null)
        {
            var query = this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(j => j.Status == status.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(j => j.Title.Contains(search) || j.Location.Contains(search));

            return query.OrderByDescending(j => j.CreatedAt).ToList();
        }

        public JobPosting? GetById(int id)
        {
            return this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .FirstOrDefault(j => j.Id == id);
        }

        public void AddJob(JobPosting job, List<int>? skillIds = null)
        {
            job.CreatedAt = DateTime.UtcNow;
            if (skillIds != null)
            {
                foreach (var skillId in skillIds.Distinct())
                {
                    job.RequiredSkills.Add(new JobRequiredSkill
                    {
                        SkillId = skillId,
                        IsMandatory = true
                    });
                }
            }

            this.dbContext.JobPostings.Add(job);
            this.dbContext.SaveChanges();
        }

        public void UpdateJob(int id, JobPosting job, List<int>? skillIds = null)
        {
            var data = this.dbContext.JobPostings
                .Include(j => j.RequiredSkills)
                .FirstOrDefault(j => j.Id == id);

            if (data == null)
                return;

            data.Title = job.Title;
            data.Description = job.Description;
            data.Requirements = job.Requirements;
            data.DepartmentId = job.DepartmentId;
            data.HiringManagerId = job.HiringManagerId;
            data.SalaryMin = job.SalaryMin;
            data.SalaryMax = job.SalaryMax;
            data.Location = job.Location;
            data.JobType = job.JobType;
            data.Deadline = job.Deadline;
            data.Status = job.Status;

            if (skillIds != null)
            {
                this.dbContext.JobRequiredSkills.RemoveRange(data.RequiredSkills);
                foreach (var skillId in skillIds.Distinct())
                {
                    this.dbContext.JobRequiredSkills.Add(new JobRequiredSkill
                    {
                        JobPostingId = data.Id,
                        SkillId = skillId,
                        IsMandatory = true
                    });
                }
            }

            this.dbContext.SaveChanges();
        }

        public void CloseJob(int id)
        {
            var data = this.dbContext.JobPostings.FirstOrDefault(j => j.Id == id);
            if (data == null)
                return;

            data.Status = 2; // Closed
            this.dbContext.SaveChanges();
        }

        public void ArchiveJob(int id)
        {
            var data = this.dbContext.JobPostings.FirstOrDefault(j => j.Id == id);
            if (data == null)
                return;

            data.Status = 3; // Archived
            this.dbContext.SaveChanges();
        }

        public void DeleteJob(int id)
        {
            var data = this.dbContext.JobPostings.FirstOrDefault(j => j.Id == id);
            if (data == null)
                return;

            this.dbContext.JobPostings.Remove(data);
            this.dbContext.SaveChanges();
        }
    }
}
