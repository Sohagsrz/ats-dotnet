using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using HireFlow.Common.DTOs.Interview;
using HireFlow.Common.DTOs.JobOffer;
using HireFlow.Common.DTOs.Evaluation;
using Microsoft.AspNetCore.Authorization;
namespace HireFlow.MVC.Controllers;

public class DashboardController : Controller
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _configuration;

    public DashboardController(
        IHttpClientFactory factory,
        IConfiguration configuration)
    {
        _factory = factory;
        _configuration = configuration;
    }

    public async Task<IActionResult> Index()
    {
        var client = _factory.CreateClient();

        var baseUrl = _configuration["ApiSettings:BaseUrl"];

        var interviews = await client.GetFromJsonAsync<List<InterviewDto>>(
            baseUrl + "api/Interviews");

        var offers = await client.GetFromJsonAsync<List<JobOfferDto>>(
            baseUrl + "api/JobOffers");

        interviews ??= new List<InterviewDto>();
        offers ??= new List<JobOfferDto>();

        ViewBag.TotalInterviews = interviews.Count;

        ViewBag.UpcomingInterviews = interviews.Count(x =>
            x.ScheduledDate.Date >= DateTime.Today &&
            x.Status != "Cancelled");

        ViewBag.TotalOffers = offers.Count;

        ViewBag.PendingOffers = offers.Count(x =>
            x.Status == "Pending");

        int pendingEvaluations = 0;

        foreach (var interview in interviews)
        {
            if (interview.Status == "Cancelled")
                continue;

            var evaluations =
                await client.GetFromJsonAsync<List<CandidateEvaluationDto>>(
                    baseUrl +
                    $"api/CandidateEvaluations/interview/{interview.Id}");

            if (evaluations == null || evaluations.Count == 0)
            {
                pendingEvaluations++;
            }
        }

        ViewBag.PendingEvaluations = pendingEvaluations;

        return View();
    }
}
