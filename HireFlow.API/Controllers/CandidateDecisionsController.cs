using HireFlow.BLL.Services.Interfaces;
using HireFlow.Common.DTOs.Selection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HireFlow.API.Controllers;

[Authorize(Roles = "HiringManager,Admin,Recruiter")]
[Route("api/[controller]")]
[ApiController]
public class CandidateDecisionsController : ControllerBase
{
    private readonly ICandidateDecisionService _service;

    public CandidateDecisionsController(
        ICandidateDecisionService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var decisions = await _service.GetAllAsync();
        return Ok(decisions);
    }

    [HttpGet("application/{jobApplicationId}")]
    public async Task<IActionResult> GetByApplicationId(
        int jobApplicationId)
    {
        var decision = await _service.GetByApplicationIdAsync(
            jobApplicationId);

        if (decision == null)
            return NotFound("No decision found.");

        return Ok(decision);
    }

    [HttpPost]
    public async Task<IActionResult> SaveDecision(
        CreateCandidateDecisionDto dto)
    {
        try
        {
            var result = await _service.SaveDecisionAsync(dto);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}