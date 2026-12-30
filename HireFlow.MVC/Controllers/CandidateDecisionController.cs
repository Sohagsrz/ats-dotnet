using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Authorize(Roles = $"{UserRoles.HiringManager},{UserRoles.Admin}")]
    public class CandidateDecisionController : Controller
    {
        private readonly HiringManagerApiClient _hmClient;
        private readonly RecruiterApiClient _recruiterClient;

        public CandidateDecisionController(HiringManagerApiClient hmClient, RecruiterApiClient recruiterClient)
        {
            _hmClient = hmClient;
            _recruiterClient = recruiterClient;
        }

        public async Task<IActionResult> Index()
        {
            var decisions = await _hmClient.GetDecisionsAsync();
            var evaluations = await _hmClient.GetAllEvaluationsAsync();
            ViewBag.Evaluations = evaluations;
            return View(decisions);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? applicationId = null)
        {
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(new CreateCandidateDecisionDto
            {
                JobApplicationId = applicationId ?? 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCandidateDecisionDto dto)
        {
            var (success, error) = await _hmClient.SaveDecisionAsync(dto);
            if (success)
            {
                TempData["ApplicationMessage"] = "Candidate decision saved.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = string.IsNullOrWhiteSpace(error) ? "Unable to save decision." : error;
            ViewBag.Applicants = await _recruiterClient.GetAllApplicantsAsync();
            return View(dto);
        }
    }
}
