using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Authorize(Roles = $"{UserRoles.HiringManager},{UserRoles.Admin}")]
    public class EvaluationController : Controller
    {
        private readonly HiringManagerApiClient _hmClient;

        public EvaluationController(HiringManagerApiClient hmClient)
        {
            _hmClient = hmClient;
        }

        public async Task<IActionResult> Index(int? interviewId = null)
        {
            var evaluations = interviewId.HasValue && interviewId.Value > 0
                ? await _hmClient.GetEvaluationsByInterviewAsync(interviewId.Value)
                : await _hmClient.GetAllEvaluationsAsync();

            ViewBag.InterviewId = interviewId;
            return View(evaluations);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? interviewId = null)
        {
            ViewBag.Interviews = await _hmClient.GetInterviewsAsync();
            return View(new CreateCandidateEvaluationDto
            {
                InterviewId = interviewId ?? 0,
                TechnicalScore = 3,
                CommunicationScore = 3,
                ProblemSolvingScore = 3,
                CulturalFitScore = 3
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCandidateEvaluationDto dto)
        {
            if (dto.TechnicalScore < 1 || dto.TechnicalScore > 5 ||
                dto.CommunicationScore < 1 || dto.CommunicationScore > 5 ||
                dto.ProblemSolvingScore < 1 || dto.ProblemSolvingScore > 5 ||
                dto.CulturalFitScore < 1 || dto.CulturalFitScore > 5)
            {
                ViewBag.Error = "All scores must be between 1 and 5.";
                ViewBag.Interviews = await _hmClient.GetInterviewsAsync();
                return View(dto);
            }

            var (success, error) = await _hmClient.CreateEvaluationAsync(dto);
            if (success)
            {
                TempData["ApplicationMessage"] = "Evaluation submitted and candidate stage updated to Evaluated.";
                return RedirectToAction(nameof(Index), new { interviewId = dto.InterviewId });
            }

            ViewBag.Error = string.IsNullOrWhiteSpace(error) ? "Unable to save evaluation." : error;
            ViewBag.Interviews = await _hmClient.GetInterviewsAsync();
            return View(dto);
        }
    }
}
