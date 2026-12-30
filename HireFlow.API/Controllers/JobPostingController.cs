using AutoMapper;
using HireFlow.BLL.Repository.Recruiter;
using HireFlow.Common.DTOs;
using HireFlow.DAL.EF.Models;
using HireFlow.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HireFlow.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{UserRoles.Recruiter},{UserRoles.HiringManager},{UserRoles.Admin}")]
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
            return Ok(_mapper.Map<JobPostingDTO>(newJob));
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
}
