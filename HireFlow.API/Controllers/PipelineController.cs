using HireFlow.BLL.Repository.Recruiter;
using HireFlow.BLL.Repository.Storage;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{UserRoles.Recruiter},{UserRoles.HiringManager},{UserRoles.Admin}")]
    public class PipelineController : ControllerBase
    {
        private readonly IPipelineService pipelineService;
        private readonly IFileStorageService fileStorageService;

        public PipelineController(IPipelineService pipelineService, IFileStorageService fileStorageService)
        {
            this.pipelineService = pipelineService;
            this.fileStorageService = fileStorageService;
        }

        [HttpGet("dashboard")]
        public IActionResult GetDashboard()
        {
            var data = this.pipelineService.GetDashboard();
            return Ok(data);
        }

        [HttpGet("applicants")]
        public IActionResult GetAllApplicants(int jobId = 0)
        {
            var data = this.pipelineService.GetAllApplicants(jobId == 0 ? null : jobId);
            return Ok(data);
        }

        [HttpGet("job/{jobPostingId}/applicants")]
        public IActionResult GetApplicantsForJob(
            int jobPostingId,
            string skill = "",
            int minExperience = -1,
            int stage = -1,
            string search = "")
        {
            var data = this.pipelineService.GetApplicantsForJob(
                jobPostingId,
                skill,
                minExperience == -1 ? null : minExperience,
                stage == -1 ? null : stage,
                search);
            return Ok(data);
        }

        [HttpGet("applicants/{id}")]
        public IActionResult GetApplicant(int id)
        {
            var data = this.pipelineService.GetApplicantById(id);
            if (data == null)
                return NotFound("Applicant not found");

            return Ok(data);
        }

        [HttpGet("applicants/{id}/resume")]
        public IActionResult DownloadResume(int id)
        {
            var (resumePath, resumeFileName) = this.pipelineService.GetResumeInfo(id);
            if (string.IsNullOrWhiteSpace(resumePath))
                return NotFound("Resume not found");

            var physicalPath = this.fileStorageService.GetPhysicalPath(resumePath);
            if (!System.IO.File.Exists(physicalPath))
                return NotFound("Resume file missing on disk");

            var bytes = System.IO.File.ReadAllBytes(physicalPath);

            var fileName = string.IsNullOrWhiteSpace(resumeFileName) ? $"resume_{id}.pdf" : resumeFileName;
            Response.Headers.ContentDisposition = $"inline; filename=\"{fileName}\"";
            return File(bytes, "application/pdf");
        }

        [HttpPut("applicants/{id}/stage")]
        public IActionResult UpdateStage(int id, UpdateStageDTO dto)
        {
            var updated = this.pipelineService.UpdateStage(id, dto.NewStage, dto.ScreeningNotes);
            if (!updated)
                return NotFound("Applicant not found");

            return Ok("Applicant Stage Updated");
        }

        [HttpPost("applicants/{id}/ai-analyze")]
        public IActionResult AnalyzeWithAI(int id)
        {
            var data = this.pipelineService.AnalyzeWithAI(id);
            if (data == null)
                return NotFound("Applicant not found");

            return Ok(data);
        }
    }
}
