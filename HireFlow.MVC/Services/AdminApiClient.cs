using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;
using System.Net.Http.Json;
using System.Text.Json;

namespace HireFlow.MVC.Services;

public class AdminApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AdminApiClient(HttpClient http)
    {
        _http = http;
    }

    public AdminAnalyticsDTO GetAnalytics()
    {
        return _http.GetFromJsonAsync<AdminAnalyticsDTO>("api/admin/analytics", JsonOptions).GetAwaiter().GetResult()
            ?? new AdminAnalyticsDTO();
    }

    public List<UserSummaryDTO> GetUsers()
    {
        return _http.GetFromJsonAsync<List<UserSummaryDTO>>("api/admin/users", JsonOptions).GetAwaiter().GetResult()
            ?? new List<UserSummaryDTO>();
    }

    public UserSummaryDTO CreateUser(CreateUserRequestDTO request)
    {
        var response = _http.PostAsJsonAsync("api/admin/users", request).GetAwaiter().GetResult();
        if (response.IsSuccessStatusCode)
        {
            return response.Content.ReadFromJsonAsync<UserSummaryDTO>(JsonOptions).GetAwaiter().GetResult()
                ?? new UserSummaryDTO();
        }

        return new UserSummaryDTO { Error = response.Content.ReadAsStringAsync().GetAwaiter().GetResult() };
    }

    public bool ToggleUserActive(string id)
    {
        return _http.PatchAsync($"api/admin/users/{id}/toggle-active", null).GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public bool UpdateUserRole(string id, string role)
    {
        return _http.PatchAsJsonAsync($"api/admin/users/{id}/role", new UpdateUserRoleDTO { Role = role }).GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public List<DepartmentDTO> GetDepartments()
    {
        return _http.GetFromJsonAsync<List<DepartmentDTO>>("api/admin/departments", JsonOptions).GetAwaiter().GetResult()
            ?? new List<DepartmentDTO>();
    }

    public bool CreateDepartment(DepartmentUpsertDTO dto)
    {
        return _http.PostAsJsonAsync("api/admin/departments", dto).GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public bool UpdateDepartment(int id, DepartmentUpsertDTO dto)
    {
        return _http.PutAsJsonAsync($"api/admin/departments/{id}", dto).GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public bool DeleteDepartment(int id)
    {
        return _http.DeleteAsync($"api/admin/departments/{id}").GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public List<SkillDTO> GetSkills()
    {
        return _http.GetFromJsonAsync<List<SkillDTO>>("api/admin/skills", JsonOptions).GetAwaiter().GetResult()
            ?? new List<SkillDTO>();
    }

    public bool CreateSkill(SkillUpsertDTO dto)
    {
        return _http.PostAsJsonAsync("api/admin/skills", dto).GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public bool UpdateSkill(int id, SkillUpsertDTO dto)
    {
        return _http.PutAsJsonAsync($"api/admin/skills/{id}", dto).GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public bool DeleteSkill(int id)
    {
        return _http.DeleteAsync($"api/admin/skills/{id}").GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public List<AuditLogDTO> GetAuditLogs(int take = 100)
    {
        return _http.GetFromJsonAsync<List<AuditLogDTO>>($"api/admin/audit-logs?take={take}", JsonOptions).GetAwaiter().GetResult()
            ?? new List<AuditLogDTO>();
    }

    public byte[] ExportHiringReportCsv()
    {
        return _http.GetByteArrayAsync("api/admin/reports/export").GetAwaiter().GetResult();
    }

    public List<SystemSettingDTO> GetSettings()
    {
        return _http.GetFromJsonAsync<List<SystemSettingDTO>>("api/admin/settings", JsonOptions).GetAwaiter().GetResult()
            ?? new List<SystemSettingDTO>();
    }

    public bool UpsertSetting(SystemSettingUpsertDTO dto)
    {
        return _http.PostAsJsonAsync("api/admin/settings", dto).GetAwaiter().GetResult().IsSuccessStatusCode;
    }

    public bool DeleteSetting(int id)
    {
        return _http.DeleteAsync($"api/admin/settings/{id}").GetAwaiter().GetResult().IsSuccessStatusCode;
    }
}
