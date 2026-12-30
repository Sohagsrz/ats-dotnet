using HireFlow.BLL.Repository.Candidate;
using HireFlow.BLL.Repository.Storage;
using HireFlow.BLL.Repository.User;
using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;

namespace HireFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = $"{UserRoles.Applicant},{UserRoles.Recruiter},{UserRoles.HiringManager},{UserRoles.Admin}")]
    public class CandidateProfilesController : ControllerBase
    {
        private readonly ICandidateProfileService _candidateProfileService;
        private readonly IUserService _userService;
        private readonly IFileStorageService _fileStorageService;

        public CandidateProfilesController(
            ICandidateProfileService candidateProfileService,
            IUserService userService,
            IFileStorageService fileStorageService)
        {
            _candidateProfileService = candidateProfileService;
            _userService = userService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet("{userId}")]
        public IActionResult GetByUserId(string userId)
        {
            var profile = _candidateProfileService.GetByUserId(userId);
            if (profile == null || profile.Id == null)
                return NotFound();

            return Ok(profile);
        }

        [HttpGet("{userId}/form")]
        public IActionResult GetFormByUserId(string userId)
        {
            var profile = _candidateProfileService.GetByUserId(userId);
            if (profile == null)
                return NotFound();

            return Ok(profile);
        }

        [HttpPost("{userId}")]
        public IActionResult Create(string userId, [FromForm] CandidateProfileCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (_userService.GetUserById(userId) == null)
                return NotFound();

            if (_candidateProfileService.Exists(userId))
                return BadRequest("Candidate profile already exists for this user.");

            if (dto.SelectedSkillIds.Distinct().Count() != dto.SelectedSkillIds.Count)
                return BadRequest("Select each skill only once.");

            try
            {
                _candidateProfileService.Create(userId, dto);
                var resultDTO = _candidateProfileService.GetByUserId(userId);
                return CreatedAtAction(nameof(GetByUserId), new { userId = userId }, resultDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }


        [HttpPut("{userId}")]
        public IActionResult Update(string userId, [FromForm] CandidateProfileUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!_candidateProfileService.Exists(userId))
                return NotFound();

            if (dto.SelectedSkillIds.Distinct().Count() != dto.SelectedSkillIds.Count)
                return BadRequest("Select each skill only once.");

            try
            {
                _candidateProfileService.Update(userId, dto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        // GET: api/candidateprofiles/{userId}/photo
        [HttpGet("{userId}/photo")]
        public IActionResult GetPhoto(string userId)
        {
            var profile = _candidateProfileService.GetByUserId(userId);
            if (profile == null || profile.Id == null || string.IsNullOrWhiteSpace(profile.ProfilePhotoPath))
                return NotFound();

            var fullPath = _fileStorageService.GetPhysicalPath(profile.ProfilePhotoPath);
            if (!System.IO.File.Exists(fullPath))
                return NotFound();

            var ext = Path.GetExtension(fullPath).ToLowerInvariant();
            var contentType = ext switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            return PhysicalFile(fullPath, contentType);
        }
    }
}
