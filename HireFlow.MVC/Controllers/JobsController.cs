using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Route("jobs")]
    public class JobsController : Controller
    {
        private readonly JobBoardApiClient _jobApiClient;
        private readonly JobApplicationApiClient _applicationApiClient;

        public JobsController(JobBoardApiClient jobApiClient, JobApplicationApiClient applicationApiClient)
        {
            _jobApiClient = jobApiClient;
            _applicationApiClient = applicationApiClient;
        }

        [HttpGet("browse")]
        public async Task<IActionResult> Browse(
            string? search,
            int? departmentId,
            string? location,
            string? jobType,
            int? skillId,
            string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;

            ViewBag.UserId = resolvedUserId;
            ViewBag.Search = search;
            ViewBag.DepartmentId = departmentId;
            ViewBag.Location = location;
            ViewBag.JobType = jobType;
            ViewBag.SkillId = skillId;
            ViewBag.Departments = await _jobApiClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobApiClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobApiClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobApiClient.GetSkillsAsync();

            var jobs = await _jobApiClient.BrowseAsync(search, departmentId, location, jobType, skillId);
            return View(jobs);
        }

        [HttpGet("details/{id:int}")]
        public async Task<IActionResult> Details(int id, string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            var job = await _jobApiClient.GetByIdAsync(id);
            if (job == null)
                return NotFound();

            ViewBag.UserId = resolvedUserId;
            if (!string.IsNullOrWhiteSpace(resolvedUserId))
            {
                ViewBag.SkillGap = await _jobApiClient.GetSkillGapAsync(id, resolvedUserId);
                ViewBag.Application = await _applicationApiClient.GetForJobAsync(resolvedUserId, id);
            }

            return View(job);
        }
    }
}
