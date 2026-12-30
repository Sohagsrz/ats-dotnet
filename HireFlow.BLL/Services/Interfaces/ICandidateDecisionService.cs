using HireFlow.Common.DTOs.Selection;

namespace HireFlow.BLL.Services.Interfaces;

public interface ICandidateDecisionService
{
    Task<List<CandidateDecisionDto>> GetAllAsync();

    Task<CandidateDecisionDto?> GetByApplicationIdAsync(int jobApplicationId);

    Task<CandidateDecisionDto> SaveDecisionAsync(
        CreateCandidateDecisionDto dto);
}