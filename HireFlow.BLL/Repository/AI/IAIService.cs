using HireFlow.Common.DTOs.Admin;

namespace HireFlow.BLL.Repository.AI;

public interface IAIService
{
    AIResponseDTO GenerateText(AIRequestDTO request);
}
