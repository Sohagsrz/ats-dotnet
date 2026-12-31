using HireFlow.Common.DTOs;
using HireFlow.Common.Enums;
using System.Collections.Generic;

namespace HireFlow.MVC.Models
{
    public class BreadcrumbItem
    {
        public string Label { get; set; } = string.Empty;
        public string? Url { get; set; }
    }

    public class BreadcrumbViewModel
    {
        public List<BreadcrumbItem> Items { get; set; } = new List<BreadcrumbItem>();
    }

    public class SkeletonViewModel
    {
        public string Variant { get; set; } = "list";
        public int Count { get; set; } = 3;
    }

    public class StageStepperViewModel
    {
        public ApplicationStage? CurrentStage { get; set; }
        public bool Compact { get; set; }
    }

    public class ApplicationCardViewModel
    {
        public JobApplicationReadDTO Application { get; set; } = new JobApplicationReadDTO();
        public string JobTitle { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string? StatusNote { get; set; }
        public string? UserId { get; set; }
    }

    public class JobCardViewModel
    {
        public JobPostingReadDTO Job { get; set; } = new JobPostingReadDTO();
        public string? UserId { get; set; }
    }

    public class ProfileCompletionViewModel
    {
        public int Percentage { get; set; }
        public List<string> MissingItems { get; set; } = new List<string>();
        public bool IsComplete => Percentage >= 100;

        public static ProfileCompletionViewModel FromProfile(CandidateProfileReadDTO? profile)
        {
            var result = new ProfileCompletionViewModel();
            if (profile == null || profile.Id == null)
            {
                result.MissingItems.Add("Profile not created");
                return result;
            }

            var checks = new (bool Done, string Label)[]
            {
                (!string.IsNullOrWhiteSpace(profile.FullName), "Full name"),
                (!string.IsNullOrWhiteSpace(profile.Phone), "Phone"),
                (profile.BirthDate.HasValue, "Date of birth"),
                (!string.IsNullOrWhiteSpace(profile.Address), "Address"),
                (profile.ExperienceYears.HasValue, "Experience"),
                (!string.IsNullOrWhiteSpace(profile.ProfilePhotoPath), "Profile photo"),
                (profile.SelectedSkillIds.Count > 0, "Skills"),
                (profile.Projects.Count > 0, "Projects"),
                (profile.Education.Count > 0, "Education"),
                (!string.IsNullOrWhiteSpace(profile.PortfolioUrl) || !string.IsNullOrWhiteSpace(profile.LinkedInUrl) || profile.OtherLinks.Count > 0, "Links")
            };

            int completed = 0;
            foreach (var check in checks)
            {
                if (check.Done)
                    completed++;
                else
                    result.MissingItems.Add(check.Label);
            }

            result.Percentage = (int)System.Math.Round((double)completed / checks.Length * 100);
            return result;
        }
    }

    public class SidebarViewModel
    {
        public string? UserId { get; set; }
        public bool IsLoadingOrOffline { get; set; }
        public bool ShowProfileCard { get; set; } = true;
        public bool ShowCompletionCard { get; set; } = false;
        public ProfileCompletionViewModel ProfileCompletion { get; set; } = new ProfileCompletionViewModel();
        public CandidateProfileReadDTO? Profile { get; set; }
        public List<string> SkillNames { get; set; } = new List<string>();
        public List<ApplicationCardViewModel> ActiveApplications { get; set; } = new List<ApplicationCardViewModel>();
    }

    public class CvViewButtonViewModel
    {
        public string Url { get; set; } = string.Empty;
        public string Label { get; set; } = "CV";
        public string? FileName { get; set; }
        public string CssClass { get; set; } = "btn btn-sm btn-outline";
    }

    public class CountdownViewModel
    {
        public string TargetIso { get; set; } = string.Empty;
        public string Label { get; set; } = "Starts in";
    }

    public class DatePickerViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string? Value { get; set; }
        public string Placeholder { get; set; } = "Pick a date";
    }

    public class HomeFeedViewModel
    {
        public string? UserId { get; set; }
        public bool IsLoadingOrOffline { get; set; }
        public List<JobCardViewModel> RecommendedJobs { get; set; } = new List<JobCardViewModel>();
        public List<NotificationReadDTO> RecentNotifications { get; set; } = new List<NotificationReadDTO>();
    }

    public class SkillSelectorViewModel
    {
        public string Id { get; set; } = "skill-selector";
        public string InputName { get; set; } = "SelectedSkillIds";
        public List<SkillReadDTO> Skills { get; set; } = new List<SkillReadDTO>();
        public List<int> SelectedIds { get; set; } = new List<int>();
        public int? MaxItems { get; set; }
        public string Placeholder { get; set; } = "Search and select skills...";
    }

    public class SearchSelectViewModel
    {
        public string Id { get; set; } = "search-select";
        public string Placeholder { get; set; } = "Select...";
        public string SearchPlaceholder { get; set; } = "Search...";
        public List<SelectOptionDTO> Options { get; set; } = new List<SelectOptionDTO>();
        public List<string> SelectedValues { get; set; } = new List<string>();
        public bool IsMultiSelect { get; set; }
        public bool AllowClear { get; set; } = true;
        public string? InputName { get; set; }
        public string? FilterGroup { get; set; }
        public string MatchMode { get; set; } = "exact"; // exact, contains, min
        public bool Compact { get; set; }
        public bool AlignRight { get; set; }
        public string MenuWidthClass { get; set; } = "w-60";
    }

    public class FilterOptionViewModel
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public bool Selected { get; set; }
    }

    public class FilterSectionViewModel
    {
        public string Key { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = "filter"; // grid, pin, clock, filter, layers, brief
        public bool OpenByDefault { get; set; }
        public string MatchMode { get; set; } = "exact"; // exact, contains, min
        public List<FilterOptionViewModel> Options { get; set; } = new List<FilterOptionViewModel>();
    }

    public class FilterSidebarViewModel
    {
        public string Id { get; set; } = "hf-filter-sidebar";
        public string TargetSelector { get; set; } = "[data-hf-filter-list]";
        public string SearchPlaceholder { get; set; } = "Search...";
        public string? InitialSearch { get; set; }
        public int PageSize { get; set; } = 0; // 0 = no pagination
        public List<FilterSectionViewModel> Sections { get; set; } = new List<FilterSectionViewModel>();
    }
}
