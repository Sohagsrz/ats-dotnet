using HireFlow.Common.DTOs;
using System.Collections.Generic;

namespace HireFlow.BLL.Repository.Candidate
{
    public interface IJobBoardService
    {
        List<JobPostingReadDTO> Browse(string? search, int? departmentId, string? location, string? jobType, int? skillId);
        JobPostingReadDTO? GetById(int id);
        List<DepartmentReadDTO> GetDepartments();
        List<SelectOptionDTO> GetLocations();
        List<SelectOptionDTO> GetJobTypes();
        List<SkillReadDTO> GetSkills();
        SkillGapReadDTO? GetSkillGap(int jobPostingId, string userId);
    }
}
