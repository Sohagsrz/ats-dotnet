using HireFlow.Common.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HireFlow.BLL.Repository.HiringManager
{
    public interface ICandidateEvaluationService
    {
        Task<List<CandidateEvaluationDto>> GetAllAsync();
        Task<CandidateEvaluationDto?> GetByIdAsync(int id);
        Task<List<CandidateEvaluationDto>> GetByInterviewAsync(int interviewId);
        Task<CandidateEvaluationDto> CreateAsync(CreateCandidateEvaluationDto dto);
        double CalculateOverallScore(int technicalScore, int communicationScore, int problemSolvingScore, int culturalFitScore);
        string GetRecommendation(double overallScore);
    }
}
