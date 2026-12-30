using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Authorize(Roles = $"{UserRoles.HiringManager},{UserRoles.Admin}")]
    public class InterviewController : Controller
    {
        private readonly HiringManagerApiClient _hmClient;
        private readonly RecruiterApiClient _recruiterClient;

        public InterviewController(HiringManagerApiClient hmClient, RecruiterApiClient recruiterClient)
        {
            _hmClient = hmClient;
            _recruiterClient = recruiterClient;
        }

        public async Task<IActionResult> Index()
        {
            var interviews = await _hmClient.GetInterviewsAsync();
            return View(interviews);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? applicationId = null)
        {
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(new CreateInterviewDto
            {
                JobApplicationId = applicationId ?? 0,
                ScheduledDate = DateTime.Today.AddDays(2),
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 0, 0),
                Mode = "Online"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateInterviewDto dto)
        {
            if (dto.EndTime <= dto.StartTime)
            {
                ViewBag.Error = "End time must be after start time.";
                ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
                return View(dto);
            }

            var (success, error) = await _hmClient.ScheduleInterviewAsync(dto);
            if (success)
            {
                TempData["ApplicationMessage"] = "Interview scheduled successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = string.IsNullOrWhiteSpace(error) ? "Unable to schedule interview." : error;
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> Reschedule(int id)
        {
            var interview = await _hmClient.GetInterviewByIdAsync(id);
            if (interview == null)
                return NotFound();

            var dto = new CreateInterviewDto
            {
                JobApplicationId = interview.JobApplicationId,
                InterviewerId = interview.InterviewerId,
                ScheduledDate = interview.ScheduledDate,
                StartTime = interview.StartTime,
                EndTime = interview.EndTime,
                Mode = interview.Mode,
                MeetingLinkOrLocation = interview.MeetingLinkOrLocation,
                Notes = interview.Notes
            };

            ViewBag.InterviewId = id;
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reschedule(int id, CreateInterviewDto dto)
        {
            if (dto.EndTime <= dto.StartTime)
            {
                ViewBag.Error = "End time must be after start time.";
                ViewBag.InterviewId = id;
                ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
                return View(dto);
            }

            var (success, error) = await _hmClient.RescheduleInterviewAsync(id, dto);
            if (success)
            {
                TempData["ApplicationMessage"] = "Interview rescheduled successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = string.IsNullOrWhiteSpace(error) ? "Unable to reschedule interview." : error;
            ViewBag.InterviewId = id;
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var ok = await _hmClient.CancelInterviewAsync(id);
            TempData[ok ? "ApplicationMessage" : "ApplicationError"] = ok
                ? "Interview cancelled."
                : "Failed to cancel interview.";
            return RedirectToAction(nameof(Index));
        }
    }
}
