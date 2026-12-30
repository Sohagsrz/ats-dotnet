using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Authorize(Roles = $"{UserRoles.Recruiter},{UserRoles.Admin}")]
    public class RecruiterController : Controller
    {
        private readonly RecruiterApiClient _recruiterClient;
        private readonly JobBoardApiClient _jobBoardClient;

        public RecruiterController(RecruiterApiClient recruiterClient, JobBoardApiClient jobBoardClient)
        {
            _recruiterClient = recruiterClient;
            _jobBoardClient = jobBoardClient;
        }

        public async Task<IActionResult> Dashboard()
        {
            var model = await _recruiterClient.GetDashboardAsync();
            var jobs = await _recruiterClient.GetJobsAsync();
            ViewBag.AllJobs = jobs;
            ViewBag.RecentJobs = jobs.ToList();
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            return View(model);
        }

        public async Task<IActionResult> Jobs(JobStatus? status = null, string? search = null)
        {
            var jobs = await _recruiterClient.GetJobsAsync(status, search);
            ViewBag.SelectedStatus = status;
            ViewBag.Search = search;
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(jobs);
        }

        public async Task<IActionResult> JobDetails(int id)
        {
            var job = await _recruiterClient.GetJobByIdAsync(id);
            if (job == null)
                return RedirectToAction(nameof(Jobs));

            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            ViewBag.Applicants = await _recruiterClient.GetApplicantsForJobAsync(id);
            return View(job);
        }

        [HttpGet]
        public async Task<IActionResult> CreateJob()
        {
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(new CreateJobPosting
            {
                DepartmentId = (int)DepartmentType.SoftwareEngineering,
                RecruiterId = 1,
                HiringManagerId = (int)HiringManagerAssignee.JannatulFerdous,
                Deadline = DateTime.Today.AddDays(30),
                Status = JobStatus.Active
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob(CreateJobPosting dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
                ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
                ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
                ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
                return View(dto);
            }

            var created = await _recruiterClient.CreateJobAsync(dto);
            if (created)
            {
                TempData["ApplicationMessage"] = "Job posting created successfully.";
                return RedirectToAction(nameof(Jobs));
            }

            TempData["ApplicationError"] = "Failed to create job posting.";
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> EditJob(int id)
        {
            var job = await _recruiterClient.GetJobByIdAsync(id);
            if (job == null)
                return RedirectToAction(nameof(Jobs));

            var model = new UpdateJobPosting
            {
                Title = job.Title,
                Description = job.Description,
                Requirements = job.Requirements,
                DepartmentId = job.DepartmentId,
                HiringManagerId = job.HiringManagerId,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                Location = job.Location,
                JobType = job.JobType,
                Deadline = job.Deadline,
                Status = job.Status,
                RequiredSkillIds = job.RequiredSkillIds
            };

            ViewBag.JobId = id;
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(int id, UpdateJobPosting dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.JobId = id;
                ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
                ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
                ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
                ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
                return View(dto);
            }

            var updated = await _recruiterClient.UpdateJobAsync(id, dto);
            if (updated)
            {
                TempData["ApplicationMessage"] = "Job posting updated successfully.";
                return RedirectToAction(nameof(Jobs));
            }

            TempData["ApplicationError"] = "Failed to update job posting.";
            ViewBag.JobId = id;
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseJob(int id)
        {
            var ok = await _recruiterClient.CloseJobAsync(id);
            TempData[ok ? "ApplicationMessage" : "ApplicationError"] = ok ? "Job closed." : "Failed to close job.";
            return RedirectToAction(nameof(Jobs));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ArchiveJob(int id)
        {
            var ok = await _recruiterClient.ArchiveJobAsync(id);
            TempData[ok ? "ApplicationMessage" : "ApplicationError"] = ok ? "Job archived." : "Failed to archive job.";
            return RedirectToAction(nameof(Jobs));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var ok = await _recruiterClient.DeleteJobAsync(id);
            TempData[ok ? "ApplicationMessage" : "ApplicationError"] = ok ? "Job deleted." : "Failed to delete job.";
            return RedirectToAction(nameof(Jobs));
        }

        public async Task<IActionResult> Applicants(int id, string? skill = null, int? minExperience = null, ApplicationStage? stage = null, string? search = null)
        {
            var jobs = await _recruiterClient.GetJobsAsync();
            var job = jobs.FirstOrDefault(j => j.Id == id) ?? await _recruiterClient.GetJobByIdAsync(id);
            if (job == null)
                return RedirectToAction(nameof(Jobs));

            var applicants = await _recruiterClient.GetApplicantsForJobAsync(id, skill, minExperience, stage, search);
            ViewBag.Job = job;
            ViewBag.Jobs = jobs;
            ViewBag.Skill = skill;
            ViewBag.MinExperience = minExperience;
            ViewBag.Stage = stage;
            ViewBag.Search = search;
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(applicants);
        }

        public async Task<IActionResult> Pipeline(int? jobId = null)
        {
            var jobs = await _recruiterClient.GetJobsAsync();
            var applicants = await _recruiterClient.GetAllApplicantsAsync(jobId);

            ViewBag.Jobs = jobs;
            ViewBag.SelectedJobId = jobId;
            ViewBag.SelectedJob = jobId.HasValue ? jobs.FirstOrDefault(j => j.Id == jobId.Value) : null;
            ViewBag.Departments = await _jobBoardClient.GetDepartmentsAsync();
            ViewBag.Locations = await _jobBoardClient.GetLocationsAsync();
            ViewBag.JobTypes = await _jobBoardClient.GetJobTypesAsync();
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(applicants);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStage(int applicationId, ApplicationStage newStage, string? screeningNotes, int? jobId, string returnTo = "Pipeline")
        {
            var dto = new UpdateStageDTO { NewStage = newStage, ScreeningNotes = screeningNotes ?? string.Empty };
            var ok = await _recruiterClient.UpdateStageAsync(applicationId, dto);
            TempData[ok ? "ApplicationMessage" : "ApplicationError"] = ok
                ? $"Candidate moved to {newStage}."
                : "Failed to update candidate stage.";

            if (returnTo == "Applicants" && jobId.HasValue)
                return RedirectToAction(nameof(Applicants), new { id = jobId.Value });

            return RedirectToAction(nameof(Pipeline), new { jobId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStageAjax(int applicationId, ApplicationStage newStage)
        {
            var dto = new UpdateStageDTO { NewStage = newStage, ScreeningNotes = string.Empty };
            var ok = await _recruiterClient.UpdateStageAsync(applicationId, dto);
            if (!ok)
                return BadRequest(new { success = false, message = "Failed to update candidate stage." });

            return Ok(new { success = true, stage = newStage.ToString() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnalyzeAI(int applicationId, int jobId)
        {
            var result = await _recruiterClient.AnalyzeAIAsync(applicationId);
            TempData[result != null ? "ApplicationMessage" : "ApplicationError"] = result != null
                ? "AI match score refreshed."
                : "Failed to analyze applicant.";

            return RedirectToAction(nameof(Applicants), new { id = jobId });
        }

        [HttpGet]
        public async Task<IActionResult> ViewResume(int id)
        {
            var resume = await _recruiterClient.GetResumeAsync(id);
            if (resume == null)
                return NotFound();

            Response.Headers.ContentDisposition = $"inline; filename=\"{resume.Value.FileName}\"";
            return File(resume.Value.Bytes, "application/pdf");
        }
    }
}
