using HireFlow.BLL.Services.Interfaces;
using HireFlow.Common.DTOs.Evaluation;
using HireFlow.DAL.EF;
using HireFlow.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.BLL.Services.Implementations;

public class CandidateEvaluationService
    : ICandidateEvaluationService
{
    private readonly HireFlowDbContext _context;

    public CandidateEvaluationService(HireFlowDbContext context)
    {
        _context = context;
    }

    public async Task<CandidateEvaluationDto?> GetByIdAsync(int id)
    {
        var evaluation = await _context.CandidateEvaluations
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (evaluation == null)
            return null;

        return MapToDto(evaluation);
    }

    public async Task<List<CandidateEvaluationDto>> GetByInterviewAsync(
        int interviewId)
    {
        var evaluations = await _context.CandidateEvaluations
            .AsNoTracking()
            .Where(x => x.InterviewId == interviewId)
            .ToListAsync();

        return evaluations.Select(MapToDto).ToList();
    }

    public async Task<CandidateEvaluationDto> CreateAsync(
        CreateCandidateEvaluationDto dto)
    {
        ValidateScore(dto.TechnicalScore);
        ValidateScore(dto.CommunicationScore);
        ValidateScore(dto.ProblemSolvingScore);
        ValidateScore(dto.CulturalFitScore);

        var interviewExists = await _context.Interviews
            .AnyAsync(x => x.Id == dto.InterviewId);

        if (!interviewExists)
            throw new InvalidOperationException(
                "Interview not found.");

        var overallScore = CalculateOverallScore(
            dto.TechnicalScore,
            dto.CommunicationScore,
            dto.ProblemSolvingScore,
            dto.CulturalFitScore);

        var evaluation = new CandidateEvaluation
        {
            InterviewId = dto.InterviewId,
            EvaluatorId = dto.EvaluatorId,
            TechnicalScore = dto.TechnicalScore,
            CommunicationScore = dto.CommunicationScore,
            ProblemSolvingScore = dto.ProblemSolvingScore,
            CulturalFitScore = dto.CulturalFitScore,
            OverallScore = overallScore,
            Comments = dto.Comments,
            Recommendation = GetRecommendation(overallScore),
            EvaluatedAt = DateTime.UtcNow
        };

        _context.CandidateEvaluations.Add(evaluation);

        await _context.SaveChangesAsync();

        return MapToDto(evaluation);
    }

    public double CalculateOverallScore(
        int technicalScore,
        int communicationScore,
        int problemSolvingScore,
        int culturalFitScore)
    {
        ValidateScore(technicalScore);
        ValidateScore(communicationScore);
        ValidateScore(problemSolvingScore);
        ValidateScore(culturalFitScore);

        return Math.Round(
            (technicalScore +
             communicationScore +
             problemSolvingScore +
             culturalFitScore) / 4.0,
            2);
    }

    public string GetRecommendation(double overallScore)
    {
        if (overallScore >= 4.5)
            return "Strong Hire";

        if (overallScore >= 3.5)
            return "Hire";

        if (overallScore >= 2.5)
            return "Hold";

        return "Reject";
    }

    private static void ValidateScore(int score)
    {
        if (score < 1 || score > 5)
        {
            throw new ArgumentOutOfRangeException(
                nameof(score),
                "Evaluation score must be between 1 and 5.");
        }
    }

    private static CandidateEvaluationDto MapToDto(
        CandidateEvaluation evaluation)
    {
        return new CandidateEvaluationDto
        {
            Id = evaluation.Id,
            InterviewId = evaluation.InterviewId,
            EvaluatorId = evaluation.EvaluatorId,
            TechnicalScore = evaluation.TechnicalScore,
            CommunicationScore = evaluation.CommunicationScore,
            ProblemSolvingScore = evaluation.ProblemSolvingScore,
            CulturalFitScore = evaluation.CulturalFitScore,
            OverallScore = evaluation.OverallScore,
            Comments = evaluation.Comments,
            Recommendation = evaluation.Recommendation
        };
    }
}