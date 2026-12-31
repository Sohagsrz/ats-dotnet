using HireFlow.Common.DTOs;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.ViewComponents
{
    public class NotificationBellViewModel
    {
        public string? UserId { get; set; }
        public int UnreadCount { get; set; }
        public bool RenderDrawerOnly { get; set; }
        public List<NotificationReadDTO> Recent { get; set; } = new List<NotificationReadDTO>();
    }

    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly NotificationApiClient _apiClient;

        public NotificationBellViewComponent(NotificationApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool renderDrawerOnly = false)
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? HttpContext.Request.Query["userId"].FirstOrDefault();

            var vm = new NotificationBellViewModel
            {
                UserId = userId,
                RenderDrawerOnly = renderDrawerOnly
            };
            if (string.IsNullOrWhiteSpace(userId))
                return View(vm);

            try
            {
                var all = await _apiClient.GetAllByUserIdAsync(userId);
                vm.UnreadCount = all.Count(x => !x.IsRead);
                vm.Recent = all;
            }
            catch
            {
            }

            return View(vm);
        }
    }
}
