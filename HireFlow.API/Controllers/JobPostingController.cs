using AutoMapper;
using HireFlow.BLL.Repositories;
using HireFlow.Common.DTO.JobPosting;
using HireFlow.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace HireFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class JobPostingController : ControllerBase
{
    private readonly IJobService jobService;
    private readonly IMapper _mapper;

    public JobPostingController(IJobService jobService, IMapper mapper)
    {
        this.jobService = jobService;
        this._mapper = mapper;
    }

    [HttpGet]
    public IActionResult GetJobs([FromQuery] int? status = null, [FromQuery] string? search = null)
    {
        var data = this.jobService.GetAll(status, search);
        if (data == null)
            return NotFound("No Job Data found");

        var jobs = _mapper.Map<List<JobPostingDTO>>(data);
        return Ok(jobs);
    }

    [HttpGet("{id}")]
    public IActionResult GetJob(int id)
    {
        var data = this.jobService.GetById(id);
        if (data == null)
            return NotFound("No Individual Job Data found");

        var job = _mapper.Map<JobPostingDTO>(data);
        return Ok(job);
    }

    [HttpPost]
    public IActionResult CreateJob(CreateJobPosting job)
    {
        JobPosting newJob = _mapper.Map<JobPosting>(job);
        this.jobService.AddJob(newJob, job.RequiredSkillIds);
        return Ok("Job Data Saved");
    }

    [HttpPut("{id}")]
    public IActionResult UpdateJob(int id, UpdateJobPosting job)
    {
        JobPosting updatedJob = _mapper.Map<JobPosting>(job);
        this.jobService.UpdateJob(id, updatedJob, job.RequiredSkillIds);
        return Ok("Job Updated");
    }

    [HttpPatch("{id}/close")]
    public IActionResult CloseJob(int id)
    {
        this.jobService.CloseJob(id);
        return Ok("Job Closed");
    }

    [HttpPatch("{id}/archive")]
    public IActionResult ArchiveJob(int id)
    {
        this.jobService.ArchiveJob(id);
        return Ok("Job Archived");
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteJob(int id)
    {
        this.jobService.DeleteJob(id);
        return Ok("Job Removed");
    }
}
