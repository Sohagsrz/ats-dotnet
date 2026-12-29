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

    public class SidebarViewModel
    {
        public string? UserId { get; set; }
        public bool IsLoadingOrOffline { get; set; }
        public bool ShowProfileCard { get; set; } = true;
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

    public class HomeFeedViewModel
    {
        public string? UserId { get; set; }
        public bool IsLoadingOrOffline { get; set; }
        public List<JobCardViewModel> RecommendedJobs { get; set; } = new List<JobCardViewModel>();
        public List<NotificationReadDTO> RecentNotifications { get; set; } = new List<NotificationReadDTO>();
    }
}
