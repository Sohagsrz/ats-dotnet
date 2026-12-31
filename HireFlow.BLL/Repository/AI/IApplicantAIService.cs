using HireFlow.Common.DTOs;
using System.Threading.Tasks;

namespace HireFlow.BLL.Repository.AI
{
    public interface IApplicantAIService
    {
        Task<ProfileSummaryResultDTO> CreateProfileSummary(string userId, CandidateProfileFinalDTO profileDto);
        Task<(bool Success, string? ErrorMessage, SkillFitAnalysisReadDTO? Data)> CheckSkillFit(string userId, JobApplicationSendDTO dto);
    }
}
