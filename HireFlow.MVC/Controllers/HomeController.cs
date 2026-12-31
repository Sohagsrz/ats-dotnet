using HireFlow.MVC.Models;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly JobBoardApiClient _jobApiClient;
        private readonly NotificationApiClient _notificationApiClient;

        public HomeController(JobBoardApiClient jobApiClient, NotificationApiClient notificationApiClient)
        {
            _jobApiClient = jobApiClient;
            _notificationApiClient = notificationApiClient;
        }

        public async Task<IActionResult> Index(string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            ViewBag.UserId = resolvedUserId;

            var vm = new HomeFeedViewModel { UserId = resolvedUserId };
            try
            {
                var jobs = await _jobApiClient.BrowseAsync(null, null, null, null, null);
                vm.RecommendedJobs = jobs
                    .Select(j => new JobCardViewModel { Job = j, UserId = resolvedUserId })
                    .ToList();

                if (!string.IsNullOrWhiteSpace(resolvedUserId))
                {
                    var notes = await _notificationApiClient.GetAllByUserIdAsync(resolvedUserId);
                    vm.RecentNotifications = notes.Take(4).ToList();
                }
            }
            catch
            {
                vm.IsLoadingOrOffline = true;
            }

            return View(vm);
        }

        public IActionResult Privacy(string? userId)
        {
            ViewBag.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
