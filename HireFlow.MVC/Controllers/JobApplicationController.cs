using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.MVC.Models;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Route("job-applications")]
    [Authorize(Roles = $"{UserRoles.Applicant},{UserRoles.Admin}")]
    public class JobApplicationController : Controller
    {
        private readonly JobApplicationApiClient _apiClient;
        private readonly CandidateProfileApiClient _profileApiClient;
        private readonly JobBoardApiClient _jobBoardClient;

        public JobApplicationController(
            JobApplicationApiClient apiClient,
            CandidateProfileApiClient profileApiClient,
            JobBoardApiClient jobBoardClient)
        {
            _apiClient = apiClient;
            _profileApiClient = profileApiClient;
            _jobBoardClient = jobBoardClient;
        }

        [HttpGet("")]
        public async Task<IActionResult> MyApplications(string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var profile = await _profileApiClient.GetFormByUserIdAsync(resolvedUserId);
            if (profile == null)
                return NotFound();

            if (profile.Id == null)
                return RedirectToAction("Create", "CandidateProfile", new { userId = resolvedUserId });

            var applications = await _apiClient.GetAllByUserIdAsync(resolvedUserId);
            var jobs = await _jobBoardClient.BrowseAsync(null, null, null, null, null);
            var jobMap = jobs.ToDictionary(j => j.Id);

            foreach (var app in applications)
            {
                if (!jobMap.ContainsKey(app.JobPostingId))
                {
                    var missingJob = await _jobBoardClient.GetByIdAsync(app.JobPostingId);
                    if (missingJob != null)
                        jobMap[app.JobPostingId] = missingJob;
                }
            }

            var cards = applications.Select(a =>
            {
                jobMap.TryGetValue(a.JobPostingId, out var job);
                return new ApplicationCardViewModel
                {
                    Application = a,
                    JobTitle = job?.Title ?? $"Job Posting #{a.JobPostingId}",
                    DepartmentName = job?.DepartmentName ?? "Engineering",
                    Location = job != null ? $"{job.Location}, Bangladesh" : "Bangladesh",
                    UserId = resolvedUserId
                };
            }).ToList();

            ViewBag.UserId = resolvedUserId;
            return View(cards);
        }

        [HttpGet("apply/{jobPostingId:int}")]
        public async Task<IActionResult> Apply(int jobPostingId, string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var application = await _apiClient.GetForJobAsync(resolvedUserId, jobPostingId);
            if (application == null)
                return RedirectToAction("Create", "CandidateProfile", new { userId = resolvedUserId });

            var profile = await _profileApiClient.GetFormByUserIdAsync(resolvedUserId);
            var completion = ProfileCompletionViewModel.FromProfile(profile);
            ViewBag.UserId = resolvedUserId;
            ViewBag.Job = await _jobBoardClient.GetByIdAsync(jobPostingId);
            ViewBag.IsProfileComplete = completion.IsComplete;
            ViewBag.ProfileCompletionPercentage = completion.Percentage;
            if (application.Id.HasValue && application.SubmissionStatus == CandidateApplicationStatus.Send)
            {
                ViewBag.Interviews = await _apiClient.GetInterviewsAsync(resolvedUserId, application.Id.Value);
                ViewBag.Offer = await _apiClient.GetOfferAsync(resolvedUserId, application.Id.Value);
            }
            return View("JobApplicationForm", application);
        }

        [HttpPost("draft")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDraft(string? userId, JobApplicationDraftDTO dto)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            ViewBag.UserId = resolvedUserId;

            if (!ModelState.IsValid)
            {
                var current = await _apiClient.GetForJobAsync(resolvedUserId, dto.JobPostingId);
                if (current == null)
                    return RedirectToAction("Create", "CandidateProfile", new { userId = resolvedUserId });

                var draftProfile = await _profileApiClient.GetFormByUserIdAsync(resolvedUserId);
                ViewBag.Job = await _jobBoardClient.GetByIdAsync(dto.JobPostingId);
                ViewBag.IsProfileComplete = ProfileCompletionViewModel.FromProfile(draftProfile).IsComplete;
                current.ApplicationStatement = dto.ApplicationStatement;
                return View("JobApplicationForm", current);
            }

            var (success, errorMessage) = await _apiClient.SaveDraftAsync(resolvedUserId, dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Unable to save draft.");
                var current = await _apiClient.GetForJobAsync(resolvedUserId, dto.JobPostingId);
                if (current == null)
                    return NotFound();

                var draftProfile = await _profileApiClient.GetFormByUserIdAsync(resolvedUserId);
                ViewBag.Job = await _jobBoardClient.GetByIdAsync(dto.JobPostingId);
                ViewBag.IsProfileComplete = ProfileCompletionViewModel.FromProfile(draftProfile).IsComplete;
                current.ApplicationStatement = dto.ApplicationStatement;
                return View("JobApplicationForm", current);
            }

            TempData["ApplicationMessage"] = "Draft saved successfully.";
            return RedirectToAction(nameof(Apply), new { jobPostingId = dto.JobPostingId, userId = resolvedUserId });
        }

        [HttpPost("send")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string? userId, JobApplicationSendDTO dto)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            ViewBag.UserId = resolvedUserId;

            var sendProfile = await _profileApiClient.GetFormByUserIdAsync(resolvedUserId);
            var sendCompletion = ProfileCompletionViewModel.FromProfile(sendProfile);
            ViewBag.IsProfileComplete = sendCompletion.IsComplete;
            ViewBag.Job = await _jobBoardClient.GetByIdAsync(dto.JobPostingId);

            if (!sendCompletion.IsComplete)
            {
                var current = await _apiClient.GetForJobAsync(resolvedUserId, dto.JobPostingId);
                if (current == null)
                    return RedirectToAction("Create", "CandidateProfile", new { userId = resolvedUserId });

                ModelState.AddModelError(string.Empty, "Incomplete profile. Complete your profile before sending an application.");
                current.ApplicationStatement = dto.ApplicationStatement;
                return View("JobApplicationForm", current);
            }

            if (!ModelState.IsValid)
            {
                var current = await _apiClient.GetForJobAsync(resolvedUserId, dto.JobPostingId);
                if (current == null)
                    return RedirectToAction("Create", "CandidateProfile", new { userId = resolvedUserId });

                current.ApplicationStatement = dto.ApplicationStatement;
                return View("JobApplicationForm", current);
            }

            var (success, errorMessage) = await _apiClient.SendAsync(resolvedUserId, dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Unable to submit application.");
                var current = await _apiClient.GetForJobAsync(resolvedUserId, dto.JobPostingId);
                if (current == null)
                    return NotFound();

                current.ApplicationStatement = dto.ApplicationStatement;
                return View("JobApplicationForm", current);
            }

            TempData["ApplicationMessage"] = "Application submitted successfully.";
            return RedirectToAction(nameof(MyApplications), new { userId = resolvedUserId });
        }

        [HttpPost("{applicationId:int}/withdraw-application")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(int applicationId, string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var (success, errorMessage) = await _apiClient.WithdrawAsync(resolvedUserId, applicationId);
            if (!success)
                TempData["ApplicationError"] = errorMessage ?? "Unable to withdraw application.";
            else
                TempData["ApplicationMessage"] = "Application withdrawn.";

            return RedirectToAction(nameof(MyApplications), new { userId = resolvedUserId });
        }

        [HttpGet("{applicationId:int}/resume/view")]
        public async Task<IActionResult> ViewResume(int applicationId, string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return NotFound();

            var resume = await _apiClient.GetResumeAsync(resolvedUserId, applicationId);
            if (resume == null)
                return NotFound();

            Response.Headers.ContentDisposition = $"inline; filename=\"{resume.Value.FileName}\"";
            return File(resume.Value.Bytes, "application/pdf");
        }

        [HttpGet("{applicationId:int}/resume")]
        public async Task<IActionResult> DownloadResume(int applicationId, string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return NotFound();

            var resume = await _apiClient.GetResumeAsync(resolvedUserId, applicationId);
            if (resume == null)
                return NotFound();

            return File(resume.Value.Bytes, resume.Value.ContentType, resume.Value.FileName);
        }

        [HttpPost("{applicationId:int}/offer/respond")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RespondToOffer(int applicationId, int jobPostingId, bool accept, string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var (success, errorMessage) = await _apiClient.RespondToOfferAsync(resolvedUserId, applicationId, accept);
            if (!success)
                TempData["ApplicationError"] = errorMessage ?? "Unable to process offer response.";
            else
                TempData["ApplicationMessage"] = accept ? "Job offer accepted!" : "Job offer declined.";

            return RedirectToAction(nameof(Apply), new { jobPostingId = jobPostingId, userId = resolvedUserId });
        }

        private string? GetCurrentUserId(string? userId)
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
        }
    }
}
