using HireFlow.Common.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace HireFlow.Common.Enums
{
    public enum JobStatus
    {
        [Display(Name = "Draft")]
        Draft = 0,

        [Display(Name = "Active")]
        Active = 1,

        [Display(Name = "Closed")]
        Closed = 2,

        [Display(Name = "Archived")]
        Archived = 3
    }

    public enum JobType
    {
        // IDs 0..4 preserved for existing seeded rows
        [Display(Name = "Full-Time")]
        FullTime = 0,

        [Display(Name = "Part-Time")]
        PartTime = 1,

        [Display(Name = "Contract")]
        Contract = 2,

        [Display(Name = "Internship")]
        Internship = 3,

        [Display(Name = "Remote")]
        Remote = 4,

        [Display(Name = "Onsite")]
        Onsite = 5,

        [Display(Name = "Hybrid")]
        Hybrid = 6,

        [Display(Name = "Freelance")]
        Freelance = 7
    }

    public enum InterviewModeType
    {
        [Display(Name = "Online")]
        Online = 1,

        [Display(Name = "Onsite")]
        Onsite = 2,

        [Display(Name = "Hybrid")]
        Hybrid = 3
    }

    public enum CandidateDecisionType
    {
        [Display(Name = "Selected")]
        Selected = 1,

        [Display(Name = "Rejected")]
        Rejected = 2
    }

    public enum OfferStatusType
    {
        [Display(Name = "Pending")]
        Pending = 1,

        [Display(Name = "Accepted")]
        Accepted = 2,

        [Display(Name = "Declined")]
        Declined = 3
    }

    public enum HiringManagerAssignee
    {
        [Display(Name = "Jannatul Ferdous (Hiring Manager)")]
        JannatulFerdous = 2,

        [Display(Name = "Sohag Ahmed (Hiring Manager)")]
        SohagAhmed = 3,

        [Display(Name = "Mahmudul Hasan (Engineering Lead)")]
        MahmudulHasan = 4,

        [Display(Name = "Sadia Afrin (Senior Lead)")]
        SadiaAfrin = 5
    }

    internal static class EnumDisplayHelper
    {
        public static string GetName<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            var member = typeof(TEnum).GetMember(value.ToString()).FirstOrDefault();
            var display = member?.GetCustomAttribute<DisplayAttribute>();
            return display?.Name ?? value.ToString();
        }

        public static List<SelectOptionDTO> GetOptions<TEnum>(bool valueAsName, string category) where TEnum : struct, Enum
        {
            return Enum.GetValues<TEnum>()
                .Select(v =>
                {
                    var label = GetName(v);
                    return new SelectOptionDTO
                    {
                        Value = valueAsName ? label : Convert.ToInt32(v).ToString(),
                        Label = label,
                        Category = category
                    };
                })
                .ToList();
        }
    }

    public static class JobStatusCatalog
    {
        public static string GetDisplayName(JobStatus status) => EnumDisplayHelper.GetName(status);

        public static string GetDisplayName(int status) =>
            Enum.IsDefined(typeof(JobStatus), status)
                ? GetDisplayName((JobStatus)status)
                : GetDisplayName(JobStatus.Active);

        public static List<SelectOptionDTO> GetOptions(bool valueAsName = false) =>
            EnumDisplayHelper.GetOptions<JobStatus>(valueAsName, "Status");
    }

    public static class JobTypeCatalog
    {
        public static string GetDisplayName(JobType jobType) => EnumDisplayHelper.GetName(jobType);

        public static string GetDisplayName(int jobType) =>
            Enum.IsDefined(typeof(JobType), jobType)
                ? GetDisplayName((JobType)jobType)
                : GetDisplayName(JobType.FullTime);

        public static JobType? Parse(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var normalized = value.Replace("-", "").Replace(" ", "");
            if (Enum.TryParse<JobType>(normalized, true, out var parsed))
                return parsed;

            foreach (var jt in Enum.GetValues<JobType>())
            {
                if (string.Equals(GetDisplayName(jt), value.Trim(), StringComparison.OrdinalIgnoreCase))
                    return jt;
            }

            return null;
        }

        public static List<SelectOptionDTO> GetOptions(bool valueAsName = false) =>
            EnumDisplayHelper.GetOptions<JobType>(valueAsName, "Job Type");

        public static List<SelectOptionDTO> GetOptionsByEnumValue() =>
            Enum.GetValues<JobType>()
                .Select(v => new SelectOptionDTO
                {
                    Value = v.ToString(),
                    Label = GetDisplayName(v),
                    Category = "Job Type"
                })
                .ToList();
    }

    public static class StageCatalog
    {
        public static string GetDisplayName(ApplicationStage stage) => stage switch
        {
            ApplicationStage.InterviewScheduled => "Interview Scheduled",
            ApplicationStage.OfferSent => "Offer Sent",
            _ => stage.ToString()
        };

        public static string GetCssModifier(ApplicationStage stage) => stage switch
        {
            ApplicationStage.Applied => "is-applied",
            ApplicationStage.Screening => "is-screening",
            ApplicationStage.Shortlisted => "is-shortlisted",
            ApplicationStage.InterviewScheduled => "is-interview",
            ApplicationStage.Evaluated => "is-evaluated",
            ApplicationStage.OfferSent => "is-offer",
            ApplicationStage.Hired => "is-hired",
            ApplicationStage.Rejected => "is-rejected",
            _ => "is-applied"
        };

        public static List<SelectOptionDTO> GetOptions() =>
            Enum.GetValues<ApplicationStage>()
                .Select(s => new SelectOptionDTO
                {
                    Value = s.ToString(),
                    Label = GetDisplayName(s),
                    Category = "Stage"
                })
                .ToList();
    }

    public static class HiringManagerCatalog
    {
        public static string GetDisplayName(int? id)
        {
            if (!id.HasValue)
                return "Unassigned";

            return Enum.IsDefined(typeof(HiringManagerAssignee), id.Value)
                ? EnumDisplayHelper.GetName((HiringManagerAssignee)id.Value)
                : $"Manager #{id.Value}";
        }

        public static List<SelectOptionDTO> GetOptions() =>
            EnumDisplayHelper.GetOptions<HiringManagerAssignee>(false, "Hiring Manager");
    }

    public static class InterviewModeCatalog
    {
        public static List<SelectOptionDTO> GetOptions() =>
            EnumDisplayHelper.GetOptions<InterviewModeType>(true, "Interview Mode");
    }

    public static class CandidateDecisionCatalog
    {
        public static List<SelectOptionDTO> GetOptions() =>
            EnumDisplayHelper.GetOptions<CandidateDecisionType>(true, "Decision");
    }

    public static class OfferStatusCatalog
    {
        public static List<SelectOptionDTO> GetOptions() =>
            EnumDisplayHelper.GetOptions<OfferStatusType>(true, "Offer Status");
    }
}
