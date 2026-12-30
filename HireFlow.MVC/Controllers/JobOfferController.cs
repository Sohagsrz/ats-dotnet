using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using HireFlow.Common.DTOs.JobOffer;
using Microsoft.AspNetCore.Authorization;
namespace HireFlow.MVC.Controllers;

public class JobOfferController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _configuration;

    public JobOfferController(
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

        var offers =
            await client.GetFromJsonAsync<List<JobOfferDto>>(
                ApiUrl + "api/JobOffers");

        return View(offers ?? new List<JobOfferDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateJobOfferDto dto)
    {
        if (dto.OfferedSalary <= 0)
        {
            ViewBag.Error = "Salary must be greater than zero.";
            return View(dto);
        }

        if (dto.JoiningDate.Date < DateTime.Today)
        {
            ViewBag.Error = "Joining date cannot be in the past.";
            return View(dto);
        }

        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            ApiUrl + "api/JobOffers", dto);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Error = await response.Content.ReadAsStringAsync();

        return View(dto);
    }


    [HttpPost]
    public async Task<IActionResult> UpdateStatus(
        int id, string status)
    {
        var client = _factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            ApiUrl + $"api/JobOffers/{id}/status",
            status);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] =
                await response.Content.ReadAsStringAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
