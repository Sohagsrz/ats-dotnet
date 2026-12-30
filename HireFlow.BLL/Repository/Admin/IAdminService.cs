using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;

namespace HireFlow.BLL.Repository.Admin;

public interface IAdminService
{
    Task<List<UserSummaryDTO>> GetUsersAsync();
    Task<(bool Success, UserSummaryDTO? User, string? Error)> CreateUserAsync(CreateUserRequestDTO request, string actorUserId);
    Task<(bool Success, string? Error)> ToggleUserActiveAsync(string targetUserId, string actorUserId);
    Task<(bool Success, string? Error)> UpdateUserRoleAsync(string targetUserId, string role, string actorUserId);

    Task<List<DepartmentDTO>> GetDepartmentsAsync();
    Task<DepartmentDTO?> GetDepartmentByIdAsync(int id);
    Task<DepartmentDTO> CreateDepartmentAsync(DepartmentUpsertDTO dto, string actorUserId);
    Task<bool> UpdateDepartmentAsync(int id, DepartmentUpsertDTO dto, string actorUserId);
    Task<bool> DeleteDepartmentAsync(int id, string actorUserId);

    Task<List<SkillDTO>> GetSkillsAsync();
    Task<SkillDTO?> GetSkillByIdAsync(int id);
    Task<SkillDTO> CreateSkillAsync(SkillUpsertDTO dto, string actorUserId);
    Task<bool> UpdateSkillAsync(int id, SkillUpsertDTO dto, string actorUserId);
    Task<bool> DeleteSkillAsync(int id, string actorUserId);

    Task<AdminAnalyticsDTO> GetAnalyticsAsync();
    Task<string> ExportHiringReportCsvAsync();

    Task<List<SystemSettingDTO>> GetSettingsAsync();
    Task<SystemSettingDTO> UpsertSettingAsync(SystemSettingUpsertDTO dto, string actorUserId);
    Task<bool> DeleteSettingAsync(int id, string actorUserId);
}
