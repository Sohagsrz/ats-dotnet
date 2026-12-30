using HireFlow.Common.DTO.Pipeline;
using HireFlow.Common.Enums;
using System.Collections.Generic;

namespace HireFlow.BLL.Repository.Recruiter
{
    public interface IPipelineService
    {
        DashboardDTO GetDashboard();
        List<ApplicantDTO> GetApplicantsForJob(int jobPostingId, string? skill = null, int? minExperience = null, int? stage = null, string? search = null);
        List<ApplicantDTO> GetAllApplicants(int? jobId = null);
        ApplicantDTO? GetApplicantById(int id);
        (string? ResumeFilePath, string? ResumeFileName) GetResumeInfo(int applicationId);
        bool UpdateStage(int id, ApplicationStage newStage, string? screeningNotes);
        ApplicantDTO? AnalyzeWithAI(int id);
    }
}
