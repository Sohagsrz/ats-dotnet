using HireFlow.Common.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HireFlow.BLL.Repository.HiringManager
{
    public interface ICandidateDecisionService
    {
        Task<List<CandidateDecisionDto>> GetAllAsync();
        Task<CandidateDecisionDto?> GetByApplicationIdAsync(int jobApplicationId);
        Task<CandidateDecisionDto> SaveDecisionAsync(CreateCandidateDecisionDto dto);
    }
}
