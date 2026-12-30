using HireFlow.Common.DTOs.JobOffer;

namespace HireFlow.BLL.Services.Interfaces;

public interface IJobOfferService
{
    Task<JobOfferDto?> GetByIdAsync(int id);

    Task<List<JobOfferDto>> GetAllAsync();

    Task<List<JobOfferDto>> GetByJobApplicationAsync(int jobApplicationId);

    Task<JobOfferDto> CreateAsync(CreateJobOfferDto dto);

    Task<bool> UpdateStatusAsync(int id, string status);
}
