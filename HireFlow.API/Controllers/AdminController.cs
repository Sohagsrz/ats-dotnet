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
    public async Task<IActionResult> GetUsers()
    {
        return Ok(await _adminService.GetUsersAsync());
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequestDTO request)
    {
        var (success, user, error) = await _adminService.CreateUserAsync(request, ActorUserId);
        if (!success)
            return BadRequest(new { message = error });

        return Ok(user);
    }

    [HttpPatch("users/{id}/toggle-active")]
    public async Task<IActionResult> ToggleUserActive(string id)
    {
        var (success, error) = await _adminService.ToggleUserActiveAsync(id, ActorUserId);
        if (!success)
            return BadRequest(new { message = error });

        return Ok(new { message = "User status updated." });
    }

    [HttpPatch("users/{id}/role")]
    public async Task<IActionResult> UpdateUserRole(string id, [FromBody] UpdateUserRoleDTO request)
    {
        var (success, error) = await _adminService.UpdateUserRoleAsync(id, request.Role, ActorUserId);
        if (!success)
            return BadRequest(new { message = error });

        return Ok(new { message = "User role updated." });
    }

    [HttpGet("departments")]
    public async Task<IActionResult> GetDepartments()
    {
        return Ok(await _adminService.GetDepartmentsAsync());
    }

    [HttpPost("departments")]
    public async Task<IActionResult> CreateDepartment([FromBody] DepartmentUpsertDTO dto)
    {
        var created = await _adminService.CreateDepartmentAsync(dto, ActorUserId);
        return Ok(created);
    }

    [HttpPut("departments/{id:int}")]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] DepartmentUpsertDTO dto)
    {
        var updated = await _adminService.UpdateDepartmentAsync(id, dto, ActorUserId);
        return updated ? Ok(new { message = "Department updated." }) : NotFound();
    }

    [HttpDelete("departments/{id:int}")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var deleted = await _adminService.DeleteDepartmentAsync(id, ActorUserId);
        return deleted ? Ok(new { message = "Department deleted." }) : NotFound();
    }

    [HttpGet("skills")]
    public async Task<IActionResult> GetSkills()
    {
        return Ok(await _adminService.GetSkillsAsync());
    }

    [HttpPost("skills")]
    public async Task<IActionResult> CreateSkill([FromBody] SkillUpsertDTO dto)
    {
        var created = await _adminService.CreateSkillAsync(dto, ActorUserId);
        return Ok(created);
    }

    [HttpPut("skills/{id:int}")]
    public async Task<IActionResult> UpdateSkill(int id, [FromBody] SkillUpsertDTO dto)
    {
        var updated = await _adminService.UpdateSkillAsync(id, dto, ActorUserId);
        return updated ? Ok(new { message = "Skill updated." }) : NotFound();
    }

    [HttpDelete("skills/{id:int}")]
    public async Task<IActionResult> DeleteSkill(int id)
    {
        var deleted = await _adminService.DeleteSkillAsync(id, ActorUserId);
        return deleted ? Ok(new { message = "Skill deleted." }) : NotFound();
    }

    [HttpGet("analytics")]
    public async Task<IActionResult> GetAnalytics()
    {
        return Ok(await _adminService.GetAnalyticsAsync());
    }

    [HttpGet("reports/export")]
    public async Task<IActionResult> ExportHiringReport()
    {
        var csv = await _adminService.ExportHiringReportCsvAsync();
        await _auditLogService.LogAsync(ActorUserId, "ExportReport", "JobPosting", null, "Exported hiring report CSV");
        var bytes = Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"hireflow-hiring-report-{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs([FromQuery] int take = 100)
    {
        return Ok(await _auditLogService.GetRecentAsync(take));
    }

    [HttpPost("audit-logs")]
    public async Task<IActionResult> CreateAuditLog([FromBody] AuditLogCreateDTO dto)
    {
        await _auditLogService.LogAsync(dto.UserId, dto.Action, dto.EntityName, dto.EntityId, dto.Details);
        return Ok(new { message = "Audit log recorded." });
    }

    [HttpPost("ai/generate")]
    public async Task<IActionResult> GenerateAI([FromBody] AIRequestDTO request, CancellationToken cancellationToken)
    {
        return Ok(await _aiService.GenerateTextAsync(request, cancellationToken));
    }

    [HttpGet("settings")]
    public async Task<IActionResult> GetSettings()
    {
        return Ok(await _adminService.GetSettingsAsync());
    }

    [HttpPost("settings")]
    public async Task<IActionResult> UpsertSetting([FromBody] SystemSettingUpsertDTO dto)
    {
        return Ok(await _adminService.UpsertSettingAsync(dto, ActorUserId));
    }

    [HttpDelete("settings/{id:int}")]
    public async Task<IActionResult> DeleteSetting(int id)
    {
        var deleted = await _adminService.DeleteSettingAsync(id, ActorUserId);
        return deleted ? Ok(new { message = "Setting deleted." }) : NotFound();
    }
}
