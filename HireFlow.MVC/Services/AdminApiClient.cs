using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;
using System.Net.Http.Json;
using System.Text.Json;

namespace HireFlow.MVC.Services;

public class AdminApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AdminApiClient(HttpClient http) => _http = http;

    private T Get<T>(string url, T fallback) =>
        _http.GetFromJsonAsync<T>(url, JsonOptions).GetAwaiter().GetResult() ?? fallback;

    private bool Post(string url, object body) =>
        _http.PostAsJsonAsync(url, body).GetAwaiter().GetResult().IsSuccessStatusCode;

    private bool Put(string url, object body) =>
        _http.PutAsJsonAsync(url, body).GetAwaiter().GetResult().IsSuccessStatusCode;

    private bool Delete(string url) =>
        _http.DeleteAsync(url).GetAwaiter().GetResult().IsSuccessStatusCode;

    public AdminAnalyticsDTO GetAnalytics() => Get("api/admin/analytics", new AdminAnalyticsDTO());
    public List<UserSummaryDTO> GetUsers() => Get("api/admin/users", new List<UserSummaryDTO>());

    public UserSummaryDTO CreateUser(CreateUserRequestDTO request)
    {
        var response = _http.PostAsJsonAsync("api/admin/users", request).GetAwaiter().GetResult();
        return response.IsSuccessStatusCode
            ? response.Content.ReadFromJsonAsync<UserSummaryDTO>(JsonOptions).GetAwaiter().GetResult() ?? new UserSummaryDTO()
            : new UserSummaryDTO { Error = response.Content.ReadAsStringAsync().GetAwaiter().GetResult() };
    }

    public bool ToggleUserActive(string id) =>
        _http.PatchAsync($"api/admin/users/{id}/toggle-active", null).GetAwaiter().GetResult().IsSuccessStatusCode;

    public bool UpdateUserRole(string id, string role) =>
        _http.PatchAsJsonAsync($"api/admin/users/{id}/role", new UpdateUserRoleDTO { Role = role }).GetAwaiter().GetResult().IsSuccessStatusCode;

    public List<DepartmentDTO> GetDepartments() => Get("api/admin/departments", new List<DepartmentDTO>());
    public bool CreateDepartment(DepartmentUpsertDTO dto) => Post("api/admin/departments", dto);
    public bool UpdateDepartment(int id, DepartmentUpsertDTO dto) => Put($"api/admin/departments/{id}", dto);
    public bool DeleteDepartment(int id) => Delete($"api/admin/departments/{id}");

    public List<SkillDTO> GetSkills() => Get("api/admin/skills", new List<SkillDTO>());
    public bool CreateSkill(SkillUpsertDTO dto) => Post("api/admin/skills", dto);
    public bool UpdateSkill(int id, SkillUpsertDTO dto) => Put($"api/admin/skills/{id}", dto);
    public bool DeleteSkill(int id) => Delete($"api/admin/skills/{id}");

    public List<AuditLogDTO> GetAuditLogs(int take = 100) => Get($"api/admin/audit-logs?take={take}", new List<AuditLogDTO>());
    public byte[] ExportHiringReportCsv() => _http.GetByteArrayAsync("api/admin/reports/export").GetAwaiter().GetResult();

    public List<SystemSettingDTO> GetSettings() => Get("api/admin/settings", new List<SystemSettingDTO>());
    public bool UpsertSetting(SystemSettingUpsertDTO dto) => Post("api/admin/settings", dto);
    public bool DeleteSetting(int id) => Delete($"api/admin/settings/{id}");
}
