using HireFlow.BLL.Services.Interfaces;
using HireFlow.Common.DTOs.Selection;
using HireFlow.DAL.EF;
using HireFlow.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.BLL.Services.Implementations;

public class CandidateDecisionService : ICandidateDecisionService
{
    private readonly HireFlowDbContext _context;

    public CandidateDecisionService(HireFlowDbContext context)
    {
        _context = context;
    }

    public async Task<List<CandidateDecisionDto>> GetAllAsync()
    {
        return await _context.CandidateDecisions
            .Select(x => new CandidateDecisionDto
            {
                Id = x.Id,
                JobApplicationId = x.JobApplicationId,
                Decision = x.Decision,
                Remarks = x.Remarks,
                DecisionBy = x.DecisionBy,
                DecisionDate = x.DecisionDate
            })
            .ToListAsync();
    }

    public async Task<CandidateDecisionDto?> GetByApplicationIdAsync(
        int jobApplicationId)
    {
        var decision = await _context.CandidateDecisions
            .FirstOrDefaultAsync(x =>
                x.JobApplicationId == jobApplicationId);

        if (decision == null)
            return null;

        return new CandidateDecisionDto
        {
            Id = decision.Id,
            JobApplicationId = decision.JobApplicationId,
            Decision = decision.Decision,
            Remarks = decision.Remarks,
            DecisionBy = decision.DecisionBy,
            DecisionDate = decision.DecisionDate
        };
    }

    public async Task<CandidateDecisionDto> SaveDecisionAsync(
        CreateCandidateDecisionDto dto)
    {
        if (dto.JobApplicationId <= 0)
            throw new ArgumentException("Invalid Job Application ID.");

        if (string.IsNullOrWhiteSpace(dto.Decision) ||
            (dto.Decision != "Selected" &&
             dto.Decision != "Rejected"))
        {
            throw new ArgumentException(
                "Decision must be Selected or Rejected.");
        }

        if (string.IsNullOrWhiteSpace(dto.DecisionBy))
            throw new ArgumentException("Decision By is required.");

        var decision = await _context.CandidateDecisions
            .FirstOrDefaultAsync(x =>
                x.JobApplicationId == dto.JobApplicationId);

        if (decision == null)
        {
            decision = new CandidateDecision
            {
                JobApplicationId = dto.JobApplicationId
            };

            _context.CandidateDecisions.Add(decision);
        }

        decision.Decision = dto.Decision;
        decision.Remarks = dto.Remarks;
        decision.DecisionBy = dto.DecisionBy;
        decision.DecisionDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new CandidateDecisionDto
        {
            Id = decision.Id,
            JobApplicationId = decision.JobApplicationId,
            Decision = decision.Decision,
            Remarks = decision.Remarks,
            DecisionBy = decision.DecisionBy,
            DecisionDate = decision.DecisionDate
        };
    }
}