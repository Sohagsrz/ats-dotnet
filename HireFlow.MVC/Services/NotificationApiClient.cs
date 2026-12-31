using HireFlow.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace HireFlow.MVC.Services
{
    public class NotificationApiClient
    {
        private readonly HttpClient _httpClient;

        public NotificationApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<NotificationReadDTO>> GetAllByUserIdAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"api/notifications/user/{Uri.EscapeDataString(userId)}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<NotificationReadDTO>>() ?? new List<NotificationReadDTO>();
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            var response = await _httpClient.GetAsync($"api/notifications/user/{Uri.EscapeDataString(userId)}/unread-count");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<int>();
        }

        public async Task MarkAsReadAsync(string userId, int notificationId)
        {
            await _httpClient.PutAsync($"api/notifications/user/{Uri.EscapeDataString(userId)}/{notificationId}/read", null);
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            await _httpClient.PutAsync($"api/notifications/user/{Uri.EscapeDataString(userId)}/read-all", null);
        }
    }
}
