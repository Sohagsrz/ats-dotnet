using HireFlow.Common.Enums;
using HireFlow.MVC.Models;
using HireFlow.MVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HireFlow.MVC.ViewComponents
{
    public class CandidateSidebarViewComponent : ViewComponent
    {
        private readonly CandidateProfileApiClient _profileClient;
        private readonly JobBoardApiClient _jobClient;
        private readonly JobApplicationApiClient _appClient;

        public CandidateSidebarViewComponent(
            CandidateProfileApiClient profileClient,
            JobBoardApiClient jobClient,
            JobApplicationApiClient appClient)
        {
            _profileClient = profileClient;
            _jobClient = jobClient;
            _appClient = appClient;
        }

        public async Task<IViewComponentResult> InvokeAsync(bool showProfileCard = true, bool showCompletionCard = false)
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? HttpContext.Request.Query["userId"].FirstOrDefault()
                ?? (ViewBag.UserId as string);

            var vm = new SidebarViewModel
            {
                UserId = userId,
                ShowProfileCard = showProfileCard,
                ShowCompletionCard = showCompletionCard
            };
            if (string.IsNullOrWhiteSpace(userId))
                return View(vm);

            try
            {
                var profile = await _profileClient.GetFormByUserIdAsync(userId);
                var skills = await _jobClient.GetSkillsAsync();
                var jobs = await _jobClient.BrowseAsync(null, null, null, null, null);
                var apps = await _appClient.GetAllByUserIdAsync(userId);

                vm.Profile = profile;
                vm.ProfileCompletion = ProfileCompletionViewModel.FromProfile(profile);
                if (profile != null && profile.SelectedSkillIds.Count > 0)
                {
                    var skillMap = skills.ToDictionary(s => s.Id, s => s.Name);
                    vm.SkillNames = profile.SelectedSkillIds
                        .Select(id => skillMap.TryGetValue(id, out var name) ? name : $"Skill #{id}")
                        .ToList();
                }

                var jobMap = jobs.ToDictionary(j => j.Id);
                var visibleApps = apps
                    .Where(a => a.SubmissionStatus != CandidateApplicationStatus.Withdrawn)
                    .Take(2)
                    .ToList();

                foreach (var app in visibleApps)
                {
                    if (!jobMap.TryGetValue(app.JobPostingId, out var job))
                    {
                        job = await _jobClient.GetByIdAsync(app.JobPostingId);
                        if (job != null)
                            jobMap[app.JobPostingId] = job;
                    }
                    string? note = null;

                    if (app.Id.HasValue && app.SubmissionStatus == CandidateApplicationStatus.Send)
                    {
                        var interviews = await _appClient.GetInterviewsAsync(userId, app.Id.Value);

                        if (interviews.Count > 0)
                        {
                            var next = interviews[0];
                            var dt = next.ScheduledDate.Date.Add(next.StartTime);
                            note = $"Interview scheduled: {dt:MMM d, yyyy • h:mm tt}";
                        }
                        else if (app.AppliedAt.HasValue)
                        {
                            note = $"Applied: {app.AppliedAt.Value:MMM d, yyyy}";
                        }
                    }
                    else if (app.SubmissionStatus == CandidateApplicationStatus.Draft)
                    {
                        note = "Draft saved — ready to complete & send";
                    }

                    vm.ActiveApplications.Add(new ApplicationCardViewModel
                    {
                        Application = app,
                        JobTitle = job?.Title ?? $"Job Posting #{app.JobPostingId}",
                        DepartmentName = job?.DepartmentName ?? "Engineering",
                        Location = job != null ? $"{job.Location}, Bangladesh" : "Bangladesh",
                        StatusNote = note,
                        UserId = userId
                    });
                }
            }
            catch
            {
                vm.IsLoadingOrOffline = true;
            }

            return View(vm);
        }
    }
}
