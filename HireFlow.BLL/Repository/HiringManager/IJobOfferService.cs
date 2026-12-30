using HireFlow.Common.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HireFlow.BLL.Repository.HiringManager
{
    public interface IJobOfferService
    {
        Task<JobOfferDto?> GetByIdAsync(int id);
        Task<List<JobOfferDto>> GetAllAsync();
        Task<List<JobOfferDto>> GetByJobApplicationAsync(int jobApplicationId);
        Task<JobOfferDto> CreateAsync(CreateJobOfferDto dto);
        Task<bool> UpdateStatusAsync(int id, string status);
    }
}
