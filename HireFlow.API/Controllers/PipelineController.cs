using System.Text;
using AutoMapper;
using HireFlow.BLL.Repositories;
using HireFlow.Common.DTO.Pipeline;
using HireFlow.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace HireFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PipelineController : ControllerBase
{
    private readonly IPipelineService pipelineService;
    private readonly IMapper _mapper;

    public PipelineController(IPipelineService pipelineService, IMapper mapper)
    {
        this.pipelineService = pipelineService;
        this._mapper = mapper;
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
        var ndata = _mapper.Map<List<ApplicantDTO>>(data);
        return Ok(ndata);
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
        var ndata = _mapper.Map<List<ApplicantDTO>>(data);
        return Ok(ndata);
    }

    [HttpGet("applicants/{id}")]
    public IActionResult GetApplicant(int id)
    {
        var data = this.pipelineService.GetApplicantById(id);
        if (data == null)
            return NotFound("Applicant not found");

        var ddata = _mapper.Map<ApplicantDTO>(data);
        return Ok(ddata);
    }

    [HttpGet("applicants/{id}/resume")]
    public IActionResult DownloadResume(int id)
    {
        var data = this.pipelineService.GetApplicantById(id);
        if (data == null)
            return NotFound("Applicant not found");

        var fileName = string.IsNullOrWhiteSpace(data.ResumeFileName) ? $"resume_{id}.txt" : data.ResumeFileName;
        return File(Encoding.UTF8.GetBytes(data.ResumeText ?? string.Empty), "text/plain", fileName);
    }

    [HttpPost("applicants")]
    public IActionResult CreateApplicant(CreateApplicant applicant)
    {
        JobApplication napp = _mapper.Map<JobApplication>(applicant);
        this.pipelineService.AddApplicant(napp);
        return Ok("Applicant Data Saved");
    }

    [HttpPut("applicants/{id}/stage")]
    public IActionResult UpdateStage(int id, UpdateStageDTO dto)
    {
        this.pipelineService.UpdateStage(id, (int)dto.NewStage, dto.ScreeningNotes);
        return Ok("Applicant Stage Updated");
    }

    [HttpPost("applicants/{id}/ai-analyze")]
    public IActionResult AnalyzeWithAI(int id)
    {
        var data = this.pipelineService.AnalyzeWithAI(id);
        if (data == null)
            return NotFound("Applicant not found");

        var ddata = _mapper.Map<ApplicantDTO>(data);
        return Ok(ddata);
    }
}
