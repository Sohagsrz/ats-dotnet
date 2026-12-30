using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using HireFlow.Common.DTOs.Selection;
using Microsoft.AspNetCore.Authorization;
namespace HireFlow.MVC.Controllers;

public class SelectionController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _configuration;

    public SelectionController(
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

        var decisions = await client.GetFromJsonAsync<
            List<CandidateDecisionDto>>(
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
        CreateCandidateDecisionDto model)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            ApiUrl + "api/CandidateDecisions", model);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Error = await response.Content.ReadAsStringAsync();

        return View(model);
    }
}