using HireFlow.Common.DTOs;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Route("job-applications")]
    public class JobApplicationController : Controller
    {
        private readonly JobApplicationApiClient _apiClient;
        private readonly CandidateProfileApiClient _profileApiClient;

        public JobApplicationController(
            JobApplicationApiClient apiClient,
            CandidateProfileApiClient profileApiClient)
        {
            _apiClient = apiClient;
            _profileApiClient = profileApiClient;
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
            ViewBag.UserId = resolvedUserId;
            return View(applications);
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

            ViewBag.UserId = resolvedUserId;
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

        private string? GetCurrentUserId(string? userId)
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
        }
    }
}
