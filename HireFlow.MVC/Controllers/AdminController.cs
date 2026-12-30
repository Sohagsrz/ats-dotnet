using HireFlow.Common.DTOs.Admin;
using HireFlow.Common.DTOs.Auth;
using HireFlow.Common.Enums;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HireFlow.MVC.Controllers;

[Authorize(Roles = UserRoles.Admin)]
public class AdminController : Controller
{
    private readonly AdminApiClient _adminClient;

    public AdminController(AdminApiClient adminClient)
    {
        _adminClient = adminClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var analytics = await _adminClient.GetAnalyticsAsync();
        return View(analytics);
    }

    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var users = await _adminClient.GetUsersAsync();
        return View(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserRequestDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please fill in all required user fields (password min 6 chars).";
            return RedirectToAction(nameof(Users));
        }

        var (success, error) = await _adminClient.CreateUserAsync(model);
        TempData[success ? "Success" : "Error"] = success
            ? $"Created {model.Role} account for {model.Email}."
            : $"Could not create user: {error}";

        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> ToggleUserActive(string id)
    {
        var ok = await _adminClient.ToggleUserActiveAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "User status updated." : "Unable to update user status.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateUserRole(string id, string role)
    {
        var ok = await _adminClient.UpdateUserRoleAsync(id, role);
        TempData[ok ? "Success" : "Error"] = ok ? $"Updated user role to {role}." : "Unable to update role.";
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> Departments()
    {
        var departments = await _adminClient.GetDepartmentsAsync();
        return View(departments);
    }

    [HttpPost]
    public async Task<IActionResult> CreateDepartment(DepartmentUpsertDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Department name is required.";
            return RedirectToAction(nameof(Departments));
        }

        var ok = await _adminClient.CreateDepartmentAsync(model);
        TempData[ok ? "Success" : "Error"] = ok ? "Department created." : "Failed to create department.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateDepartment(int id, DepartmentUpsertDTO model)
    {
        var ok = await _adminClient.UpdateDepartmentAsync(id, model);
        TempData[ok ? "Success" : "Error"] = ok ? "Department updated." : "Failed to update department.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var ok = await _adminClient.DeleteDepartmentAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Department deleted." : "Failed to delete department.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpGet]
    public async Task<IActionResult> Skills()
    {
        var skills = await _adminClient.GetSkillsAsync();
        return View(skills);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSkill(SkillUpsertDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Skill name and category are required.";
            return RedirectToAction(nameof(Skills));
        }

        var ok = await _adminClient.CreateSkillAsync(model);
        TempData[ok ? "Success" : "Error"] = ok ? "Skill added." : "Failed to add skill.";
        return RedirectToAction(nameof(Skills));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSkill(int id, SkillUpsertDTO model)
    {
        var ok = await _adminClient.UpdateSkillAsync(id, model);
        TempData[ok ? "Success" : "Error"] = ok ? "Skill updated." : "Failed to update skill.";
        return RedirectToAction(nameof(Skills));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteSkill(int id)
    {
        var ok = await _adminClient.DeleteSkillAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Skill deleted." : "Failed to delete skill.";
        return RedirectToAction(nameof(Skills));
    }

    [HttpGet]
    public async Task<IActionResult> AuditLogs()
    {
        var logs = await _adminClient.GetAuditLogsAsync(150);
        return View(logs);
    }

    [HttpGet]
    public async Task<IActionResult> ExportReport()
    {
        var bytes = await _adminClient.ExportHiringReportCsvAsync();
        return File(bytes, "text/csv", $"hireflow-hiring-report-{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
    }

    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        var settings = await _adminClient.GetSettingsAsync();
        return View(settings);
    }

    [HttpPost]
    public async Task<IActionResult> SaveSetting(SystemSettingUpsertDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Setting key and value are required.";
            return RedirectToAction(nameof(Settings));
        }

        var ok = await _adminClient.UpsertSettingAsync(model);
        TempData[ok ? "Success" : "Error"] = ok ? $"Saved setting '{model.Key}'." : "Failed to save setting.";
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteSetting(int id)
    {
        var ok = await _adminClient.DeleteSettingAsync(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Setting deleted." : "Failed to delete setting.";
        return RedirectToAction(nameof(Settings));
    }
}
