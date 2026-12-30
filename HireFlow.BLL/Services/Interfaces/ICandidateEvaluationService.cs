using HireFlow.Common.DTOs.Evaluation;

namespace HireFlow.BLL.Services.Interfaces;

public interface ICandidateEvaluationService
{
    Task<CandidateEvaluationDto?> GetByIdAsync(int id);

    Task<List<CandidateEvaluationDto>> GetByInterviewAsync(
        int interviewId);

    Task<CandidateEvaluationDto> CreateAsync(
        CreateCandidateEvaluationDto dto);

    double CalculateOverallScore(
        int technicalScore,
        int communicationScore,
        int problemSolvingScore,
        int culturalFitScore);

    string GetRecommendation(double overallScore);
}