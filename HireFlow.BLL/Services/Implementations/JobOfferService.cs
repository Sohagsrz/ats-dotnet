using HireFlow.BLL.Services.Interfaces;
using HireFlow.Common.DTOs.JobOffer;
using HireFlow.DAL.EF;
using HireFlow.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.BLL.Services.Implementations;

public class JobOfferService : IJobOfferService
{
    private readonly HireFlowDbContext _context;

    public JobOfferService(HireFlowDbContext context)
    {
        _context = context;
    }

    public async Task<JobOfferDto?> GetByIdAsync(int id)
    {
        var offer = await _context.JobOffers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (offer == null)
            return null;

        return MapToDto(offer);
    }

    public async Task<List<JobOfferDto>> GetAllAsync()
    {
        return await _context.JobOffers
            .Select(x => new JobOfferDto
            {
                Id = x.Id,
                JobApplicationId = x.JobApplicationId,
                OfferedSalary = x.OfferedSalary,
                JoiningDate = x.JoiningDate,
                OfferTerms = x.OfferTerms,
                Status = x.Status,
                SentAt = x.SentAt,
                RespondedAt = x.RespondedAt
            })
            .ToListAsync();
    }

    public async Task<List<JobOfferDto>> GetByJobApplicationAsync(
        int jobApplicationId)
    {
        var offers = await _context.JobOffers
            .AsNoTracking()
            .Where(x => x.JobApplicationId == jobApplicationId)
            .ToListAsync();

        return offers.Select(MapToDto).ToList();
    }

    public async Task<JobOfferDto> CreateAsync(
        CreateJobOfferDto dto)
    {
        if (dto.OfferedSalary <= 0)
            throw new ArgumentException(
                "Offered salary must be greater than zero.");

        if (dto.JoiningDate.Date < DateTime.UtcNow.Date)
            throw new ArgumentException(
                "Joining date cannot be in the past.");

        var offer = new JobOffer
        {
            JobApplicationId = dto.JobApplicationId,
            OfferedSalary = dto.OfferedSalary,
            JoiningDate = dto.JoiningDate,
            OfferTerms = dto.OfferTerms,
            Status = "Pending",
            SentAt = DateTime.UtcNow
        };

        _context.JobOffers.Add(offer);

        await _context.SaveChangesAsync();

        return MapToDto(offer);
    }

    public async Task<bool> UpdateStatusAsync(
        int id,
        string status)
    {
        var allowedStatuses = new[]
        {
            "Pending",
            "Accepted",
            "Declined"
        };

        if (!allowedStatuses.Contains(status))
            throw new ArgumentException("Invalid offer status.");

        var offer = await _context.JobOffers
            .FirstOrDefaultAsync(x => x.Id == id);

        if (offer == null)
            return false;

        offer.Status = status;
        offer.RespondedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private static JobOfferDto MapToDto(JobOffer offer)
    {
        return new JobOfferDto
        {
            Id = offer.Id,
            JobApplicationId = offer.JobApplicationId,
            OfferedSalary = offer.OfferedSalary,
            JoiningDate = offer.JoiningDate,
            OfferTerms = offer.OfferTerms,
            Status = offer.Status,
            SentAt = offer.SentAt,
            RespondedAt = offer.RespondedAt
        };
    }
}