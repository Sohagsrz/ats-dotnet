using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Route("notifications")]
    public class NotificationController : Controller
    {
        private readonly NotificationApiClient _apiClient;

        public NotificationController(NotificationApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            if (string.IsNullOrWhiteSpace(resolvedUserId))
                return RedirectToAction("Login", "Account");

            var list = await _apiClient.GetAllByUserIdAsync(resolvedUserId);
            ViewBag.UserId = resolvedUserId;
            return View("Notifications", list);
        }

        [HttpPost("{notificationId:int}/read")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int notificationId, string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            if (!string.IsNullOrWhiteSpace(resolvedUserId))
                await _apiClient.MarkAsReadAsync(resolvedUserId, notificationId);

            return RedirectToAction(nameof(Index), new { userId = resolvedUserId });
        }

        [HttpPost("read-all")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead(string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            if (!string.IsNullOrWhiteSpace(resolvedUserId))
                await _apiClient.MarkAllAsReadAsync(resolvedUserId);

            return RedirectToAction(nameof(Index), new { userId = resolvedUserId });
        }
    }
}
