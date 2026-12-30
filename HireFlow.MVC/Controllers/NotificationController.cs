using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.Controllers
{
    [Route("notifications")]
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly NotificationApiClient _apiClient;

        public NotificationController(NotificationApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        [HttpPost("{notificationId:int}/read")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsRead(int notificationId, string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            if (!string.IsNullOrWhiteSpace(resolvedUserId))
                await _apiClient.MarkAsReadAsync(resolvedUserId, notificationId);

            return RedirectBack(resolvedUserId);
        }

        [HttpPost("read-all")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAllAsRead(string? userId)
        {
            var resolvedUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? userId;
            if (!string.IsNullOrWhiteSpace(resolvedUserId))
                await _apiClient.MarkAllAsReadAsync(resolvedUserId);

            return RedirectBack(resolvedUserId);
        }

        private IActionResult RedirectBack(string? userId)
        {
            var referer = Request.Headers.Referer.ToString();
            if (!string.IsNullOrWhiteSpace(referer) && Url.IsLocalUrl(new System.Uri(referer).PathAndQuery))
                return Redirect(referer);

            return RedirectToAction("Index", "Home", new { userId });
        }
    }
}
