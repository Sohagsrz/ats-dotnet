using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Route("candidate-profile")]
    [Authorize(Roles = $"{UserRoles.Applicant},{UserRoles.Admin}")]
    public class CandidateProfileController : Controller
    {
        private readonly CandidateProfileApiClient _apiClient;
        private readonly JobBoardApiClient _jobBoardClient;

        public CandidateProfileController(CandidateProfileApiClient apiClient, JobBoardApiClient jobBoardClient)
        {
            _apiClient = apiClient;
            _jobBoardClient = jobBoardClient;
        }

        // GET: /candidate-profile
        [HttpGet("")]
        public async Task<IActionResult> Index(string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var form = await _apiClient.GetFormByUserIdAsync(resolvedUserId);
            if (form == null)
                return NotFound();

            if (form.Id == null)
                return RedirectToAction(nameof(Create), new { userId = resolvedUserId });

            ViewBag.UserId = resolvedUserId;
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View("CandidateProfileForm", form);
        }

        // GET: /candidate-profile/create
        [HttpGet("create")]
        public async Task<IActionResult> Create(string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var form = await _apiClient.GetFormByUserIdAsync(resolvedUserId);
            if (form == null)
                return NotFound();

            if (form.Id != null)
                return RedirectToAction(nameof(Edit), new { userId = resolvedUserId });

            var dto = new CandidateProfileCreateDTO
            {
                FullName = form.FullName,
                Projects = new List<CandidateProjectDTO> { new CandidateProjectDTO() },
                Education = new List<CandidateEducationDTO> { new CandidateEducationDTO() }
            };

            ViewBag.UserId = resolvedUserId;
            ViewBag.Email = form.Email;
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(dto);
        }

        // POST: /candidate-profile/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string? userId, CandidateProfileCreateDTO dto)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var form = await _apiClient.GetFormByUserIdAsync(resolvedUserId);
            if (form == null)
                return NotFound();

            ViewBag.UserId = resolvedUserId;
            ViewBag.Email = form.Email;
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();

            if (form.Id != null)
                return RedirectToAction(nameof(Edit), new { userId = resolvedUserId });

            if (dto.SelectedSkillIds.Distinct().Count() != dto.SelectedSkillIds.Count)
                ModelState.AddModelError(nameof(dto.SelectedSkillIds), "Select each skill only once.");

            if (!ModelState.IsValid)
                return View(dto);

            var (success, errorMessage) = await _apiClient.CreateAsync(resolvedUserId, dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Unable to create profile.");
                return View(dto);
            }

            TempData["ProfileMessage"] = "Candidate profile created successfully.";
            return RedirectToAction(nameof(Index), new { userId = resolvedUserId });
        }

        // GET: /candidate-profile/edit
        [HttpGet("edit")]
        public async Task<IActionResult> Edit(string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var profile = await _apiClient.GetFormByUserIdAsync(resolvedUserId);
            if (profile == null)
                return NotFound();

            if (profile.Id == null)
                return RedirectToAction(nameof(Create), new { userId = resolvedUserId });

            var dto = new CandidateProfileUpdateDTO
            {
                FullName = profile.FullName,
                Phone = profile.Phone,
                BirthDate = profile.BirthDate,
                Address = profile.Address,
                ExperienceYears = profile.ExperienceYears,
                PortfolioUrl = profile.PortfolioUrl,
                LinkedInUrl = profile.LinkedInUrl,
                OtherLinks = profile.OtherLinks,
                Projects = profile.Projects,
                SelectedSkillIds = profile.SelectedSkillIds,
                Education = profile.Education,
                Certifications = profile.Certifications,
                Activities = profile.Activities
            };

            ViewBag.UserId = resolvedUserId;
            ViewBag.Email = profile.Email;
            ViewBag.ProfilePhotoPath = profile.ProfilePhotoPath;
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();
            return View(dto);
        }

        // POST: /candidate-profile/edit
        [HttpPost("edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string? userId, CandidateProfileUpdateDTO dto)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var existing = await _apiClient.GetByUserIdAsync(resolvedUserId);
            if (existing == null || existing.Id == null)
                return NotFound();

            ViewBag.UserId = resolvedUserId;
            ViewBag.Email = existing.Email;
            ViewBag.ProfilePhotoPath = existing.ProfilePhotoPath;
            ViewBag.Skills = await _jobBoardClient.GetSkillsAsync();

            if (dto.SelectedSkillIds.Distinct().Count() != dto.SelectedSkillIds.Count)
                ModelState.AddModelError(nameof(dto.SelectedSkillIds), "Select each skill only once.");

            if (!ModelState.IsValid)
                return View(dto);

            var (success, errorMessage) = await _apiClient.UpdateAsync(resolvedUserId, dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Unable to update profile.");
                return View(dto);
            }

            TempData["ProfileMessage"] = "Candidate profile updated successfully.";
            return RedirectToAction(nameof(Index), new { userId = resolvedUserId });
        }

        // GET: /candidate-profile/photo
        [HttpGet("photo")]
        public async Task<IActionResult> Photo(string? userId)
        {
            var resolvedUserId = GetCurrentUserId(userId);
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return NotFound();

            var photo = await _apiClient.GetPhotoAsync(resolvedUserId);
            if (photo == null)
                return NotFound();

            return File(photo.Value.Bytes, photo.Value.ContentType);
        }

        private string? GetCurrentUserId(string? userId)
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
        }
    }
}
