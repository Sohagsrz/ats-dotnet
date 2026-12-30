using HireFlow.Common.DTOs.Admin;

namespace HireFlow.BLL.Repository.AI;

public interface IAIService
{
    Task<AIResponseDTO> GenerateTextAsync(AIRequestDTO request, CancellationToken cancellationToken = default);
}
