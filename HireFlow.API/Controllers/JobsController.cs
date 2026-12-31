using HireFlow.BLL.Repository.Candidate;
using Microsoft.AspNetCore.Mvc;

namespace HireFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IJobBoardService _jobBoardService;

        public JobsController(IJobBoardService jobBoardService)
        {
            _jobBoardService = jobBoardService;
        }

        [HttpGet]
        public IActionResult Browse(
            [FromQuery] string? search,
            [FromQuery] int? departmentId,
            [FromQuery] string? location,
            [FromQuery] string? jobType,
            [FromQuery] int? skillId)
        {
            var jobs = _jobBoardService.Browse(search, departmentId, location, jobType, skillId);
            return Ok(jobs);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var job = _jobBoardService.GetById(id);
            if (job == null)
                return NotFound();

            return Ok(job);
        }

        [HttpGet("departments")]
        public IActionResult GetDepartments() => Ok(_jobBoardService.GetDepartments());

        [HttpGet("locations")]
        public IActionResult GetLocations() => Ok(_jobBoardService.GetLocations());

        [HttpGet("job-types")]
        public IActionResult GetJobTypes() => Ok(_jobBoardService.GetJobTypes());

        [HttpGet("skills")]
        public IActionResult GetSkills() => Ok(_jobBoardService.GetSkills());

        [HttpGet("{id:int}/skill-gap/{userId}")]
        public IActionResult GetSkillGap(int id, string userId)
        {
            var gap = _jobBoardService.GetSkillGap(id, userId);
            if (gap == null)
                return NotFound();

            return Ok(gap);
        }
    }
}
