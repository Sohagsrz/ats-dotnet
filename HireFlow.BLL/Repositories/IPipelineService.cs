using HireFlow.Common.DTO.Pipeline;
using HireFlow.DAL.Models;

namespace HireFlow.BLL.Repositories;

public interface IPipelineService
{
    DashboardDTO GetDashboard();
    List<JobApplication> GetApplicantsForJob(int jobPostingId, string? skill = null, int? minExperience = null, int? stage = null, string? search = null);
    List<JobApplication> GetAllApplicants(int? jobId = null);
    JobApplication? GetApplicantById(int id);
    void AddApplicant(JobApplication app);
    void UpdateStage(int id, int newStage, string? screeningNotes);
    JobApplication? AnalyzeWithAI(int id);
}
