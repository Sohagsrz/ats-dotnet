using HireFlow.BLL.Repository.HiringManager;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HireFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = $"{UserRoles.HiringManager},{UserRoles.Admin}")]
    public class CandidateEvaluationsController : ControllerBase
    {
        private readonly ICandidateEvaluationService _evaluationService;

        public CandidateEvaluationsController(ICandidateEvaluationService evaluationService)
        {
            _evaluationService = evaluationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var evaluations = await _evaluationService.GetAllAsync();
            return Ok(evaluations);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var evaluation = await _evaluationService.GetByIdAsync(id);
            if (evaluation == null)
                return NotFound();

            return Ok(evaluation);
        }

        [HttpGet("interview/{interviewId:int}")]
        public async Task<IActionResult> GetByInterview(int interviewId)
        {
            var evaluations = await _evaluationService.GetByInterviewAsync(interviewId);
            return Ok(evaluations);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCandidateEvaluationDto dto)
        {
            try
            {
                var evaluation = await _evaluationService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = evaluation.Id }, evaluation);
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
}
