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
    [Authorize(Roles = $"{UserRoles.HiringManager},{UserRoles.Recruiter},{UserRoles.Admin}")]
    public class InterviewsController : ControllerBase
    {
        private readonly IInterviewService _interviewService;

        public InterviewsController(IInterviewService interviewService)
        {
            _interviewService = interviewService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var interviews = await _interviewService.GetAllAsync();
            return Ok(interviews);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var interview = await _interviewService.GetByIdAsync(id);
            if (interview == null)
                return NotFound();

            return Ok(interview);
        }

        [HttpGet("application/{jobApplicationId:int}")]
        public async Task<IActionResult> GetByJobApplication(int jobApplicationId)
        {
            var interviews = await _interviewService.GetByJobApplicationAsync(jobApplicationId);
            return Ok(interviews);
        }

        [HttpPost]
        public async Task<IActionResult> Schedule(CreateInterviewDto dto)
        {
            try
            {
                var interview = await _interviewService.ScheduleAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = interview.Id }, interview);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}/reschedule")]
        public async Task<IActionResult> Reschedule(int id, CreateInterviewDto dto)
        {
            try
            {
                var result = await _interviewService.RescheduleAsync(id, dto);
                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var result = await _interviewService.CancelAsync(id);
            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
