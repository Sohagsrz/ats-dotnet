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
    public IActionResult Index()
    {
        return View(_adminClient.GetAnalytics());
    }

    [HttpGet]
    public IActionResult Users()
    {
        return View(_adminClient.GetUsers());
    }

    [HttpPost]
    public IActionResult CreateUser(CreateUserRequestDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Please fill in all required user fields (password min 6 chars).";
            return RedirectToAction(nameof(Users));
        }

        var user = _adminClient.CreateUser(model);
        TempData[string.IsNullOrEmpty(user.Error) ? "Success" : "Error"] = string.IsNullOrEmpty(user.Error)
            ? $"Created {model.Role} account for {model.Email}."
            : $"Could not create user: {user.Error}";

        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public IActionResult ToggleUserActive(string id)
    {
        var ok = _adminClient.ToggleUserActive(id);
        TempData[ok ? "Success" : "Error"] = ok ? "User status updated." : "Unable to update user status.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    public IActionResult UpdateUserRole(string id, string role)
    {
        var ok = _adminClient.UpdateUserRole(id, role);
        TempData[ok ? "Success" : "Error"] = ok ? $"Updated user role to {role}." : "Unable to update role.";
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public IActionResult Departments()
    {
        return View(_adminClient.GetDepartments());
    }

    [HttpPost]
    public IActionResult CreateDepartment(DepartmentUpsertDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Department name is required.";
            return RedirectToAction(nameof(Departments));
        }

        var ok = _adminClient.CreateDepartment(model);
        TempData[ok ? "Success" : "Error"] = ok ? "Department created." : "Failed to create department.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpPost]
    public IActionResult UpdateDepartment(int id, DepartmentUpsertDTO model)
    {
        var ok = _adminClient.UpdateDepartment(id, model);
        TempData[ok ? "Success" : "Error"] = ok ? "Department updated." : "Failed to update department.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpPost]
    public IActionResult DeleteDepartment(int id)
    {
        var ok = _adminClient.DeleteDepartment(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Department deleted." : "Failed to delete department.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpGet]
    public IActionResult Skills()
    {
        return View(_adminClient.GetSkills());
    }

    [HttpPost]
    public IActionResult CreateSkill(SkillUpsertDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Skill name and category are required.";
            return RedirectToAction(nameof(Skills));
        }

        var ok = _adminClient.CreateSkill(model);
        TempData[ok ? "Success" : "Error"] = ok ? "Skill added." : "Failed to add skill.";
        return RedirectToAction(nameof(Skills));
    }

    [HttpPost]
    public IActionResult UpdateSkill(int id, SkillUpsertDTO model)
    {
        var ok = _adminClient.UpdateSkill(id, model);
        TempData[ok ? "Success" : "Error"] = ok ? "Skill updated." : "Failed to update skill.";
        return RedirectToAction(nameof(Skills));
    }

    [HttpPost]
    public IActionResult DeleteSkill(int id)
    {
        var ok = _adminClient.DeleteSkill(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Skill deleted." : "Failed to delete skill.";
        return RedirectToAction(nameof(Skills));
    }

    [HttpGet]
    public IActionResult AuditLogs()
    {
        return View(_adminClient.GetAuditLogs(150));
    }

    [HttpGet]
    public IActionResult ExportReport()
    {
        var bytes = _adminClient.ExportHiringReportCsv();
        return File(bytes, "text/csv", $"hireflow-hiring-report-{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
    }

    [HttpGet]
    public IActionResult Settings()
    {
        return View(_adminClient.GetSettings());
    }

    [HttpPost]
    public IActionResult SaveSetting(SystemSettingUpsertDTO model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Setting key and value are required.";
            return RedirectToAction(nameof(Settings));
        }

        var ok = _adminClient.UpsertSetting(model);
        TempData[ok ? "Success" : "Error"] = ok ? $"Saved setting '{model.Key}'." : "Failed to save setting.";
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    public IActionResult DeleteSetting(int id)
    {
        var ok = _adminClient.DeleteSetting(id);
        TempData[ok ? "Success" : "Error"] = ok ? "Setting deleted." : "Failed to delete setting.";
        return RedirectToAction(nameof(Settings));
    }
}
