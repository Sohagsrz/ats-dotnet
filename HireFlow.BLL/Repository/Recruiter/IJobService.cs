using HireFlow.DAL.EF.Models;
using System.Collections.Generic;

namespace HireFlow.BLL.Repository.Recruiter
{
    public interface IJobService
    {
        List<JobPosting> GetAll(int? status = null, string? search = null);
        JobPosting? GetById(int id);
        void AddJob(JobPosting job, List<int>? skillIds = null);
        void UpdateJob(int id, JobPosting job, List<int>? skillIds = null);
        void CloseJob(int id);
        void ArchiveJob(int id);
        void DeleteJob(int id);
    }
}
