using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using HireFlow.Common.DTOs.Evaluation;
using Microsoft.AspNetCore.Authorization;
namespace HireFlow.MVC.Controllers;

public class EvaluationController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _configuration;

    public EvaluationController(
        IHttpClientFactory factory,
        IConfiguration configuration)
    {
        _factory = factory;
        _configuration = configuration;
    }

    private string ApiUrl =>
        _configuration["ApiSettings:BaseUrl"]!;

    public async Task<IActionResult> Index(int interviewId)
    {
        var client = _factory.CreateClient();

        var evaluations =
            await client.GetFromJsonAsync<List<CandidateEvaluationDto>>(
                ApiUrl + $"api/CandidateEvaluations/interview/{interviewId}");

        ViewBag.InterviewId = interviewId;

        return View(evaluations ?? new List<CandidateEvaluationDto>());
    }

    [HttpGet]
    public IActionResult Create(int interviewId)
    {
        var dto = new CreateCandidateEvaluationDto
        {
            InterviewId = interviewId
        };

        return View(dto);
    }


    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCandidateEvaluationDto dto)
    {
        if (dto.TechnicalScore < 1 || dto.TechnicalScore > 5 ||
            dto.CommunicationScore < 1 || dto.CommunicationScore > 5 ||
            dto.ProblemSolvingScore < 1 || dto.ProblemSolvingScore > 5 ||
            dto.CulturalFitScore < 1 || dto.CulturalFitScore > 5)
        {
            ViewBag.Error = "All scores must be between 1 and 5.";
            return View(dto);
        }

        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            ApiUrl + "api/CandidateEvaluations", dto);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(
                nameof(Index),
                new { interviewId = dto.InterviewId });
        }

        ViewBag.Error = await response.Content.ReadAsStringAsync();

        return View(dto);
    }
}
