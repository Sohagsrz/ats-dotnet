using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace HireFlow.MVC.Services;

public class AdminApiClient
{
    private readonly HttpClient _http;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AdminApiClient(HttpClient http, IHttpContextAccessor httpContextAccessor)
    {
        _http = http;
        _httpContextAccessor = httpContextAccessor;
    }

    private void AttachToken()
    {
        var token = _httpContextAccessor.HttpContext?.User?.FindFirst("AccessToken")?.Value;
        _http.DefaultRequestHeaders.Authorization = !string.IsNullOrWhiteSpace(token)
            ? new AuthenticationHeaderValue("Bearer", token)
            : null;
    }

    public async Task<AdminAnalyticsDTO> GetAnalyticsAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<AdminAnalyticsDTO>("api/admin/analytics", JsonOptions)
            ?? new AdminAnalyticsDTO();
    }

    public async Task<List<UserSummaryDTO>> GetUsersAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<UserSummaryDTO>>("api/admin/users", JsonOptions)
            ?? new List<UserSummaryDTO>();
    }

    public async Task<(bool Success, string? Error)> CreateUserAsync(CreateUserRequestDTO request)
    {
        AttachToken();
        var response = await _http.PostAsJsonAsync("api/admin/users", request);
        if (response.IsSuccessStatusCode) return (true, null);
        return (false, await response.Content.ReadAsStringAsync());
    }

    public async Task<bool> ToggleUserActiveAsync(string id)
    {
        AttachToken();
        var response = await _http.PatchAsync($"api/admin/users/{id}/toggle-active", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateUserRoleAsync(string id, string role)
    {
        AttachToken();
        var response = await _http.PatchAsJsonAsync($"api/admin/users/{id}/role", new UpdateUserRoleDTO { Role = role });
        return response.IsSuccessStatusCode;
    }

    public async Task<List<DepartmentDTO>> GetDepartmentsAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<DepartmentDTO>>("api/admin/departments", JsonOptions)
            ?? new List<DepartmentDTO>();
    }

    public async Task<bool> CreateDepartmentAsync(DepartmentUpsertDTO dto)
    {
        AttachToken();
        var response = await _http.PostAsJsonAsync("api/admin/departments", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateDepartmentAsync(int id, DepartmentUpsertDTO dto)
    {
        AttachToken();
        var response = await _http.PutAsJsonAsync($"api/admin/departments/{id}", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        AttachToken();
        var response = await _http.DeleteAsync($"api/admin/departments/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<SkillDTO>> GetSkillsAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<SkillDTO>>("api/admin/skills", JsonOptions)
            ?? new List<SkillDTO>();
    }

    public async Task<bool> CreateSkillAsync(SkillUpsertDTO dto)
    {
        AttachToken();
        var response = await _http.PostAsJsonAsync("api/admin/skills", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateSkillAsync(int id, SkillUpsertDTO dto)
    {
        AttachToken();
        var response = await _http.PutAsJsonAsync($"api/admin/skills/{id}", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteSkillAsync(int id)
    {
        AttachToken();
        var response = await _http.DeleteAsync($"api/admin/skills/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<AuditLogDTO>> GetAuditLogsAsync(int take = 100)
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<AuditLogDTO>>($"api/admin/audit-logs?take={take}", JsonOptions)
            ?? new List<AuditLogDTO>();
    }

    public async Task<byte[]> ExportHiringReportCsvAsync()
    {
        AttachToken();
        return await _http.GetByteArrayAsync("api/admin/reports/export");
    }

    public async Task<List<SystemSettingDTO>> GetSettingsAsync()
    {
        AttachToken();
        return await _http.GetFromJsonAsync<List<SystemSettingDTO>>("api/admin/settings", JsonOptions)
            ?? new List<SystemSettingDTO>();
    }

    public async Task<bool> UpsertSettingAsync(SystemSettingUpsertDTO dto)
    {
        AttachToken();
        var response = await _http.PostAsJsonAsync("api/admin/settings", dto);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteSettingAsync(int id)
    {
        AttachToken();
        var response = await _http.DeleteAsync($"api/admin/settings/{id}");
        return response.IsSuccessStatusCode;
    }
}
