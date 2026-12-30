using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.MVC.Models;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Route("applicant-ai")]
    [Authorize(Roles = $"{UserRoles.Applicant},{UserRoles.Admin}")]
    public class ApplicantAIController : Controller
    {
        private readonly CandidateProfileApiClient _candidateProfileApiClient;
        private readonly ApplicantAIApiClient _applicantAIApiClient;

        public ApplicantAIController(
            CandidateProfileApiClient candidateProfileApiClient,
            ApplicantAIApiClient applicantAIApiClient)
        {
            _candidateProfileApiClient = candidateProfileApiClient;
            _applicantAIApiClient = applicantAIApiClient;
        }

        [HttpPost("profile-summary")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfileSummary(string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return Unauthorized(new { success = false, message = "Sign in required." });

            // Retrieve form data JSON through CandidateProfilesController API
            var formDto = await _candidateProfileApiClient.GetFormByUserIdAsync(resolvedUserId);
            if (formDto == null || formDto.Id == null)
            {
                return Ok(new ProfileSummaryResultDTO
                {
                    Success = false,
                    IsIncomplete = true,
                    Message = "Complete your profile to generate summary"
                });
            }

            // Trigger final form DTO validation across all required fields
            var finalDto = CandidateProfileFinalDTO.FromReadDto(formDto);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(
                finalDto,
                new ValidationContext(finalDto),
                validationResults,
                validateAllProperties: true);

            if (!isValid || !finalDto.HasAnyLink() || !ProfileCompletionViewModel.FromProfile(formDto).IsComplete)
            {
                return Ok(new ProfileSummaryResultDTO
                {
                    Success = false,
                    IsIncomplete = true,
                    Message = "Complete your profile to generate summary"
                });
            }

            var result = await _applicantAIApiClient.CreateProfileSummaryAsync(resolvedUserId, formDto);
            return Ok(result);
        }

        [HttpPost("check-skill-fit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckSkillFit(string? userId, JobApplicationSendDTO dto)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return Unauthorized(new { success = false, errors = new[] { "Sign in required." } });

            var profile = await _candidateProfileApiClient.GetFormByUserIdAsync(resolvedUserId);
            if (!ProfileCompletionViewModel.FromProfile(profile).IsComplete)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = new[] { "Incomplete profile. Complete your profile before analyzing fit." }
                });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .ToList();
                return BadRequest(new { success = false, errors });
            }

            var (success, errorMessage, data) = await _applicantAIApiClient.CheckSkillFitAsync(resolvedUserId, dto);
            if (!success || data == null)
            {
                return BadRequest(new
                {
                    success = false,
                    errors = new[] { errorMessage ?? "Unable to analyze skill fit." }
                });
            }

            return Ok(new { success = true, data });
        }
    }
}
