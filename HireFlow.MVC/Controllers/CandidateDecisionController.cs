using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using HireFlow.Common.DTOs.Selection;

namespace HireFlow.MVC.Controllers;

public class CandidateDecisionController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _configuration;

    public CandidateDecisionController(
        IHttpClientFactory factory,
        IConfiguration configuration)
    {
        _factory = factory;
        _configuration = configuration;
    }

    private string ApiUrl =>
        _configuration["ApiSettings:BaseUrl"]!;

    public async Task<IActionResult> Index()
    {
        var client = _factory.CreateClient();

        var decisions =
            await client.GetFromJsonAsync<List<CandidateDecisionDto>>(
                ApiUrl + "api/CandidateDecisions");

        return View(decisions ?? new List<CandidateDecisionDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateCandidateDecisionDto());
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateCandidateDecisionDto dto)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            ApiUrl + "api/CandidateDecisions", dto);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Error =
            await response.Content.ReadAsStringAsync();

        return View(dto);
    }
}
