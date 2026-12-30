using HireFlow.BLL.Repository.AI;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace HireFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = $"{UserRoles.Applicant},{UserRoles.Admin}")]
    public class ApplicantAIController : ControllerBase
    {
        private readonly IApplicantAIService _applicantAIService;

        public ApplicantAIController(IApplicantAIService applicantAIService)
        {
            _applicantAIService = applicantAIService;
        }

        [HttpPost("{userId}/profile-summary")]
        public async Task<IActionResult> CreateProfileSummary(string userId, [FromBody] CandidateProfileReadDTO formDto)
        {
            var finalDto = CandidateProfileFinalDTO.FromReadDto(formDto);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(
                finalDto,
                new ValidationContext(finalDto),
                validationResults,
                validateAllProperties: true);

            if (!isValid || !finalDto.HasAnyLink())
            {
                return Ok(new ProfileSummaryResultDTO
                {
                    Success = false,
                    IsIncomplete = true,
                    Message = "Complete your profile to generate summary"
                });
            }

            try
            {
                var result = await _applicantAIService.CreateProfileSummary(userId, finalDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPost("{userId}/check-skill-fit")]
        public async Task<IActionResult> CheckSkillFit(string userId, [FromForm] JobApplicationSendDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _applicantAIService.CheckSkillFit(userId, dto);
                if (!result.Success)
                    return BadRequest(result.ErrorMessage);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
