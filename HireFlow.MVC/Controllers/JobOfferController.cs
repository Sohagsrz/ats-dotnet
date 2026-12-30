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
    public class JobOfferController : Controller
    {
        private readonly HiringManagerApiClient _hmClient;
        private readonly RecruiterApiClient _recruiterClient;

        public JobOfferController(HiringManagerApiClient hmClient, RecruiterApiClient recruiterClient)
        {
            _hmClient = hmClient;
            _recruiterClient = recruiterClient;
        }

        public async Task<IActionResult> Index()
        {
            var offers = await _hmClient.GetOffersAsync();
            return View(offers);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? applicationId = null)
        {
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(new CreateJobOfferDto
            {
                JobApplicationId = applicationId ?? 0,
                JoiningDate = DateTime.Today.AddDays(30)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateJobOfferDto dto)
        {
            if (dto.OfferedSalary <= 0)
            {
                ViewBag.Error = "Salary must be greater than zero.";
                ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
                return View(dto);
            }

            if (dto.JoiningDate.Date < DateTime.Today)
            {
                ViewBag.Error = "Joining date cannot be in the past.";
                ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
                return View(dto);
            }

            var (success, error) = await _hmClient.CreateOfferAsync(dto);
            if (success)
            {
                TempData["ApplicationMessage"] = "Job offer sent successfully.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = string.IsNullOrWhiteSpace(error) ? "Unable to create job offer." : error;
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var (success, error) = await _hmClient.UpdateOfferStatusAsync(id, status);
            TempData[success ? "ApplicationMessage" : "ApplicationError"] = success
                ? $"Offer marked as {status}."
                : (string.IsNullOrWhiteSpace(error) ? "Failed to update offer status." : error);

            return RedirectToAction(nameof(Index));
        }
    }
}
