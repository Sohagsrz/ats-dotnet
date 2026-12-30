using HireFlow.BLL.Repository.Admin;
using HireFlow.BLL.Repository.AI;
using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;
using HireFlow.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;

namespace HireFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = UserRoles.Admin)]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IAuditLogService _auditLogService;
    private readonly IAIService _aiService;

    public AdminController(
        IAdminService adminService,
        IAuditLogService auditLogService,
        IAIService aiService)
    {
        _adminService = adminService;
        _auditLogService = auditLogService;
        _aiService = aiService;
    }

    private string ActorUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "admin";

    [HttpGet("users")]
    public ActionResult<List<UserSummaryDTO>> GetUsers()
    {
        return Ok(_adminService.GetUsers());
    }

    [HttpPost("users")]
    public ActionResult<UserSummaryDTO> CreateUser(CreateUserRequestDTO request)
    {
        var user = _adminService.CreateUser(request, ActorUserId);
        if (!string.IsNullOrEmpty(user.Error))
            return BadRequest(new { message = user.Error });

        return Ok(user);
    }

    [HttpPatch("users/{id}/toggle-active")]
    public IActionResult ToggleUserActive(string id)
    {
        if (!_adminService.ToggleUserActive(id, ActorUserId))
            return BadRequest(new { message = "Unable to update user status." });

        return Ok(new { message = "User status updated." });
    }

    [HttpPatch("users/{id}/role")]
    public IActionResult UpdateUserRole(string id, UpdateUserRoleDTO request)
    {
        if (!_adminService.UpdateUserRole(id, request.Role, ActorUserId))
            return BadRequest(new { message = "Unable to update user role." });

        return Ok(new { message = "User role updated." });
    }

    [HttpGet("departments")]
    public ActionResult<List<DepartmentDTO>> GetDepartments()
    {
        return Ok(_adminService.GetDepartments());
    }

    [HttpPost("departments")]
    public ActionResult<DepartmentDTO> CreateDepartment(DepartmentUpsertDTO dto)
    {
        return Ok(_adminService.CreateDepartment(dto, ActorUserId));
    }

    [HttpPut("departments/{id:int}")]
    public IActionResult UpdateDepartment(int id, DepartmentUpsertDTO dto)
    {
        return _adminService.UpdateDepartment(id, dto, ActorUserId)
            ? Ok(new { message = "Department updated." })
            : NotFound();
    }

    [HttpDelete("departments/{id:int}")]
    public IActionResult DeleteDepartment(int id)
    {
        return _adminService.DeleteDepartment(id, ActorUserId)
            ? Ok(new { message = "Department deleted." })
            : NotFound();
    }

    [HttpGet("skills")]
    public ActionResult<List<SkillDTO>> GetSkills()
    {
        return Ok(_adminService.GetSkills());
    }

    [HttpPost("skills")]
    public ActionResult<SkillDTO> CreateSkill(SkillUpsertDTO dto)
    {
        return Ok(_adminService.CreateSkill(dto, ActorUserId));
    }

    [HttpPut("skills/{id:int}")]
    public IActionResult UpdateSkill(int id, SkillUpsertDTO dto)
    {
        return _adminService.UpdateSkill(id, dto, ActorUserId)
            ? Ok(new { message = "Skill updated." })
            : NotFound();
    }

    [HttpDelete("skills/{id:int}")]
    public IActionResult DeleteSkill(int id)
    {
        return _adminService.DeleteSkill(id, ActorUserId)
            ? Ok(new { message = "Skill deleted." })
            : NotFound();
    }

    [HttpGet("analytics")]
    public ActionResult<AdminAnalyticsDTO> GetAnalytics()
    {
        return Ok(_adminService.GetAnalytics());
    }

    [HttpGet("reports/export")]
    public IActionResult ExportHiringReport()
    {
        var csv = _adminService.ExportHiringReportCsv();
        _auditLogService.Log(ActorUserId, "ExportReport", "JobPosting", null, "Exported hiring report CSV");
        var bytes = Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"hireflow-hiring-report-{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
    }

    [HttpGet("audit-logs")]
    public ActionResult<List<AuditLogDTO>> GetAuditLogs(int take = 100)
    {
        return Ok(_auditLogService.GetRecent(take));
    }

    [HttpPost("audit-logs")]
    public IActionResult CreateAuditLog(AuditLogCreateDTO dto)
    {
        _auditLogService.Log(dto.UserId, dto.Action, dto.EntityName, dto.EntityId, dto.Details);
        return Ok(new { message = "Audit log recorded." });
    }

    [HttpPost("ai/generate")]
    public ActionResult<AIResponseDTO> GenerateAI(AIRequestDTO request)
    {
        return Ok(_aiService.GenerateText(request));
    }

    [HttpGet("settings")]
    public ActionResult<List<SystemSettingDTO>> GetSettings()
    {
        return Ok(_adminService.GetSettings());
    }

    [HttpPost("settings")]
    public ActionResult<SystemSettingDTO> UpsertSetting(SystemSettingUpsertDTO dto)
    {
        return Ok(_adminService.UpsertSetting(dto, ActorUserId));
    }

    [HttpDelete("settings/{id:int}")]
    public IActionResult DeleteSetting(int id)
    {
        return _adminService.DeleteSetting(id, ActorUserId)
            ? Ok(new { message = "Setting deleted." })
            : NotFound();
    }
}
