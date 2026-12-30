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
    public class JobOffersController : ControllerBase
    {
        private readonly IJobOfferService _offerService;

        public JobOffersController(IJobOfferService offerService)
        {
            _offerService = offerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var offers = await _offerService.GetAllAsync();
            return Ok(offers);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var offer = await _offerService.GetByIdAsync(id);
            if (offer == null)
                return NotFound();

            return Ok(offer);
        }

        [HttpGet("application/{jobApplicationId:int}")]
        public async Task<IActionResult> GetByJobApplication(int jobApplicationId)
        {
            var offers = await _offerService.GetByJobApplicationAsync(jobApplicationId);
            return Ok(offers);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateJobOfferDto dto)
        {
            try
            {
                var offer = await _offerService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = offer.Id }, offer);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            try
            {
                var result = await _offerService.UpdateStatusAsync(id, status);
                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
