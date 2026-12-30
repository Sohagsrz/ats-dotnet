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
    public class CandidateDecisionsController : ControllerBase
    {
        private readonly ICandidateDecisionService _service;

        public CandidateDecisionsController(ICandidateDecisionService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var decisions = await _service.GetAllAsync();
            return Ok(decisions);
        }

        [HttpGet("application/{jobApplicationId:int}")]
        public async Task<IActionResult> GetByApplicationId(int jobApplicationId)
        {
            var decision = await _service.GetByApplicationIdAsync(jobApplicationId);
            if (decision == null)
                return NotFound("No decision found.");

            return Ok(decision);
        }

        [HttpPost]
        public async Task<IActionResult> SaveDecision(CreateCandidateDecisionDto dto)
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
}
