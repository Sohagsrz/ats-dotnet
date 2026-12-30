using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using HireFlow.Common.DTOs.Interview;
using Microsoft.AspNetCore.Authorization;
namespace HireFlow.MVC.Controllers;

public class InterviewController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _configuration;

    public InterviewController(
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

        var interviews =
            await client.GetFromJsonAsync<List<InterviewDto>>(
                ApiUrl + "api/Interviews");

        return View(interviews ?? new List<InterviewDto>());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInterviewDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
        {
            ViewBag.Error = "End time must be after start time.";
            return View(dto);
        }

        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            ApiUrl + "api/Interviews", dto);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Error = await response.Content.ReadAsStringAsync();

        return View(dto);
    }

    [HttpGet]
    public async Task<IActionResult> Reschedule(int id)
    {
        var client = _factory.CreateClient();

        var interview =
            await client.GetFromJsonAsync<InterviewDto>(
                ApiUrl + $"api/Interviews/{id}");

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

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Reschedule(
        int id, CreateInterviewDto dto)
    {
        if (dto.EndTime <= dto.StartTime)
        {
            ViewBag.Error = "End time must be after start time.";
            ViewBag.InterviewId = id;
            return View(dto);
        }

        var client = _factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            ApiUrl + $"api/Interviews/{id}/reschedule", dto);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Error = await response.Content.ReadAsStringAsync();
        ViewBag.InterviewId = id;

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var client = _factory.CreateClient();

        var response = await client.PutAsync(
            ApiUrl + $"api/Interviews/{id}/cancel", null);

        if (!response.IsSuccessStatusCode)
        {
            TempData["Error"] =
                await response.Content.ReadAsStringAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
