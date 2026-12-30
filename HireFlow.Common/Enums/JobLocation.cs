using HireFlow.Common.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace HireFlow.Common.Enums
{
    public enum JobLocation
    {
        [Display(Name = "Dhaka", GroupName = "Bangladesh")]
        Dhaka = 1,

        [Display(Name = "Chattogram", GroupName = "Bangladesh")]
        Chattogram = 2,

        [Display(Name = "Remote", GroupName = "Work Mode")]
        Remote = 3,

        [Display(Name = "Hybrid", GroupName = "Work Mode")]
        Hybrid = 4,

        [Display(Name = "Sylhet", GroupName = "Bangladesh")]
        Sylhet = 5,

        [Display(Name = "Rajshahi", GroupName = "Bangladesh")]
        Rajshahi = 6,

        [Display(Name = "Khulna", GroupName = "Bangladesh")]
        Khulna = 7,

        [Display(Name = "Barishal", GroupName = "Bangladesh")]
        Barishal = 8,

        [Display(Name = "Rangpur", GroupName = "Bangladesh")]
        Rangpur = 9,

        [Display(Name = "Mymensingh", GroupName = "Bangladesh")]
        Mymensingh = 10,

        [Display(Name = "Gazipur", GroupName = "Bangladesh")]
        Gazipur = 11,

        [Display(Name = "Narayanganj", GroupName = "Bangladesh")]
        Narayanganj = 12,

        [Display(Name = "Cumilla", GroupName = "Bangladesh")]
        Cumilla = 13,

        [Display(Name = "Hybrid - Dhaka", GroupName = "Work Mode")]
        HybridDhaka = 14,

        [Display(Name = "Hybrid - Chattogram", GroupName = "Work Mode")]
        HybridChattogram = 15
    }

    public static class LocationCatalog
    {
        private static readonly List<SelectOptionDTO> AllLocations = BuildCatalog();

        public static List<SelectOptionDTO> GetAll() => AllLocations.ToList();

        public static List<string> GetAllNames() => AllLocations.Select(l => l.Label).ToList();

        private static List<SelectOptionDTO> BuildCatalog()
        {
            var type = typeof(JobLocation);
            var list = new List<SelectOptionDTO>();

            foreach (var value in Enum.GetValues<JobLocation>())
            {
                var member = type.GetMember(value.ToString()).FirstOrDefault();
                var display = member?.GetCustomAttribute<DisplayAttribute>();
                var name = display?.Name ?? value.ToString();

                list.Add(new SelectOptionDTO
                {
                    Value = name,
                    Label = name,
                    Category = display?.GroupName ?? "Location"
                });
            }

            return list;
        }
    }
}
