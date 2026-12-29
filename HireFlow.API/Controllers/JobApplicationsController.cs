using HireFlow.BLL.Services.Application;
using HireFlow.BLL.Services.Storage;
using HireFlow.Common.DTOs;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HireFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobApplicationsController : ControllerBase
    {
        private readonly IJobApplicationService _jobApplicationService;
        private readonly IFileStorageService _fileStorageService;

        public JobApplicationsController(
            IJobApplicationService jobApplicationService,
            IFileStorageService fileStorageService)
        {
            _jobApplicationService = jobApplicationService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet("user/{userId}")]
        public IActionResult GetAllByUserId(string userId)
        {
            var applications = _jobApplicationService.GetAllByUserId(userId);
            return Ok(applications);
        }

        [HttpGet("user/{userId}/job/{jobPostingId:int}")]
        public IActionResult GetForJob(string userId, int jobPostingId)
        {
            var application = _jobApplicationService.GetOrInitForJob(userId, jobPostingId);
            if (application == null)
                return NotFound();

            return Ok(application);
        }

        [HttpGet("user/{userId}/{applicationId:int}")]
        public IActionResult GetById(string userId, int applicationId)
        {
            var application = _jobApplicationService.GetById(userId, applicationId);
            if (application == null)
                return NotFound();

            return Ok(application);
        }

        [HttpPut("user/{userId}/draft")]
        public IActionResult SaveDraft(string userId, [FromForm] JobApplicationDraftDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = _jobApplicationService.SaveDraft(userId, dto);
                if (!result.Success)
                    return BadRequest(result.ErrorMessage);

                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPost("user/{userId}/send")]
        public IActionResult Send(string userId, [FromForm] JobApplicationSendDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = _jobApplicationService.Send(userId, dto);
                if (!result.Success)
                    return BadRequest(result.ErrorMessage);

                return CreatedAtAction(
                    nameof(GetById),
                    new { userId = userId, applicationId = result.Data!.Id },
                    result.Data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPut("user/{userId}/{applicationId:int}/withdraw-application")]
        public IActionResult WithdrawApplication(string userId, int applicationId)
        {
            try
            {
                var existing = _jobApplicationService.GetById(userId, applicationId);
                if (existing == null)
                    return NotFound();

                var result = _jobApplicationService.Withdraw(userId, applicationId);
                if (!result.Success)
                    return BadRequest(result.ErrorMessage);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet("user/{userId}/{applicationId:int}/resume")]
        public IActionResult DownloadResume(string userId, int applicationId)
        {
            var application = _jobApplicationService.GetById(userId, applicationId);
            if (application == null || string.IsNullOrWhiteSpace(application.ResumeFilePath))
                return NotFound();

            var fullPath = _fileStorageService.GetPhysicalPath(application.ResumeFilePath);
            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            var downloadName = string.IsNullOrWhiteSpace(application.ResumeFileName)
                ? "resume.pdf"
                : application.ResumeFileName;

            return PhysicalFile(fullPath, "application/pdf", downloadName);
        }
    }
}
