using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Authorize(Roles = $"{UserRoles.HiringManager},{UserRoles.Admin}")]
    public class DashboardController : Controller
    {
        private readonly HiringManagerApiClient _hmClient;
        private readonly RecruiterApiClient _recruiterClient;

        public DashboardController(HiringManagerApiClient hmClient, RecruiterApiClient recruiterClient)
        {
            _hmClient = hmClient;
            _recruiterClient = recruiterClient;
        }

        public async Task<IActionResult> Index()
        {
            var interviews = await _hmClient.GetInterviewsAsync();
            var evaluations = await _hmClient.GetAllEvaluationsAsync();
            var offers = await _hmClient.GetOffersAsync();
            var applicants = await _recruiterClient.GetAllApplicantsAsync();

            var evaluatedInterviewIds = evaluations.Select(e => e.InterviewId).ToHashSet();
            var scheduledAppIds = interviews
                .Where(i => i.Status != "Cancelled")
                .Select(i => i.JobApplicationId)
                .ToHashSet();

            var shortlistedAwaiting = applicants
                .Where(a => a.Stage == ApplicationStage.Shortlisted && !scheduledAppIds.Contains(a.Id))
                .ToList();

            ViewBag.TotalInterviews = interviews.Count;
            ViewBag.UpcomingInterviews = interviews.Count(x =>
                x.ScheduledDate.Date >= DateTime.Today &&
                x.Status != "Cancelled");
            ViewBag.PendingEvaluations = interviews.Count(x =>
                x.Status != "Cancelled" &&
                !evaluatedInterviewIds.Contains(x.Id));
            ViewBag.TotalOffers = offers.Count;
            ViewBag.PendingOffers = offers.Count(x => x.Status == OfferStatusType.Pending.ToString());
            ViewBag.ShortlistedAwaiting = shortlistedAwaiting;
            ViewBag.AllApplicants = applicants;
            ViewBag.UpcomingList = interviews
                .Where(x => x.Status != "Cancelled")
                .OrderBy(x => x.ScheduledDate)
                .ThenBy(x => x.StartTime)
                .ToList();

            return View();
        }
    }
}
