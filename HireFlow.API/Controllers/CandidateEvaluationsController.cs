using HireFlow.BLL.Services.Interfaces;
using HireFlow.Common.DTOs.Evaluation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HireFlow.API.Controllers;

[Authorize(Roles = "HiringManager,Admin,Recruiter")]
[ApiController]
[Route("api/[controller]")]
public class CandidateEvaluationsController : ControllerBase
{
    private readonly ICandidateEvaluationService _evaluationService;

    public CandidateEvaluationsController(
        ICandidateEvaluationService evaluationService)
    {
        _evaluationService = evaluationService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var evaluation =
            await _evaluationService.GetByIdAsync(id);

        if (evaluation == null)
            return NotFound();

        return Ok(evaluation);
    }

    [HttpGet("interview/{interviewId:int}")]
    public async Task<IActionResult> GetByInterview(int interviewId)
    {
        var evaluations =
            await _evaluationService.GetByInterviewAsync(interviewId);

        return Ok(evaluations);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCandidateEvaluationDto dto)
    {
        try
        {
            var evaluation =
                await _evaluationService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = evaluation.Id },
                evaluation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}