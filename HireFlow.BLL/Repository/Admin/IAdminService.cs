using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;

namespace HireFlow.BLL.Repository.Admin;

public interface IAdminService
{
    List<UserSummaryDTO> GetUsers();
    UserSummaryDTO CreateUser(CreateUserRequestDTO request, string actorUserId);
    bool ToggleUserActive(string targetUserId, string actorUserId);
    bool UpdateUserRole(string targetUserId, string role, string actorUserId);

    List<DepartmentDTO> GetDepartments();
    DepartmentDTO? GetDepartmentById(int id);
    DepartmentDTO CreateDepartment(DepartmentUpsertDTO dto, string actorUserId);
    bool UpdateDepartment(int id, DepartmentUpsertDTO dto, string actorUserId);
    bool DeleteDepartment(int id, string actorUserId);

    List<SkillDTO> GetSkills();
    SkillDTO? GetSkillById(int id);
    SkillDTO CreateSkill(SkillUpsertDTO dto, string actorUserId);
    bool UpdateSkill(int id, SkillUpsertDTO dto, string actorUserId);
    bool DeleteSkill(int id, string actorUserId);

    AdminAnalyticsDTO GetAnalytics();
    string ExportHiringReportCsv();

    List<SystemSettingDTO> GetSettings();
    SystemSettingDTO UpsertSetting(SystemSettingUpsertDTO dto, string actorUserId);
    bool DeleteSetting(int id, string actorUserId);
}
