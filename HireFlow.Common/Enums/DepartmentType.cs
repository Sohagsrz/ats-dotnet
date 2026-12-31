using HireFlow.Common.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;

namespace HireFlow.Common.Enums
{
    public enum DepartmentType
    {
        // Seeded IDs 1..3 preserved for existing database rows
        [Display(Name = "Software Engineering", Description = "Backend and platform engineering")]
        SoftwareEngineering = 1,

        [Display(Name = "Product & Web", Description = "Full-stack and frontend product development")]
        ProductAndWeb = 2,

        [Display(Name = "Data & Cloud", Description = "Cloud infrastructure and data systems")]
        DataAndCloud = 3,

        [Display(Name = "DevOps & Platform", Description = "CI/CD, automation, and site reliability engineering")]
        DevOpsAndPlatform = 4,

        [Display(Name = "Quality Assurance", Description = "Manual and automated software testing")]
        QualityAssurance = 5,

        [Display(Name = "AI & Machine Learning", Description = "Applied ML, LLM integration, and analytics")]
        AiAndMachineLearning = 6,

        [Display(Name = "Mobile Engineering", Description = "iOS, Android, and cross-platform mobile apps")]
        MobileEngineering = 7,

        [Display(Name = "Cybersecurity", Description = "Application security, IAM, and compliance")]
        Cybersecurity = 8,

        [Display(Name = "UI/UX Design", Description = "Product design, research, and design systems")]
        UiUxDesign = 9,

        [Display(Name = "Product Management", Description = "Product strategy, roadmaps, and delivery")]
        ProductManagement = 10,

        [Display(Name = "Business Analysis", Description = "Requirements, processes, and stakeholder alignment")]
        BusinessAnalysis = 11,

        [Display(Name = "Human Resources", Description = "Talent acquisition, people ops, and culture")]
        HumanResources = 12,

        [Display(Name = "Finance & Accounting", Description = "Financial planning, payroll, and audit")]
        FinanceAndAccounting = 13,

        [Display(Name = "Marketing & Growth", Description = "Brand, performance marketing, and content")]
        MarketingAndGrowth = 14,

        [Display(Name = "Sales & Partnerships", Description = "Enterprise sales, B2B growth, and alliances")]
        SalesAndPartnerships = 15,

        [Display(Name = "Customer Success", Description = "Onboarding, support, and client retention")]
        CustomerSuccess = 16,

        [Display(Name = "Operations & Logistics", Description = "Business operations, supply chain, and admin")]
        OperationsAndLogistics = 17
    }

    public static class DepartmentCatalog
    {
        private static readonly List<DepartmentReadDTO> AllDepartments = BuildCatalog();
        private static readonly Dictionary<int, DepartmentReadDTO> ById = AllDepartments.ToDictionary(d => d.Id);

        public static List<DepartmentReadDTO> GetAll() => AllDepartments.ToList();

        public static DepartmentReadDTO? GetById(int id) => ById.TryGetValue(id, out var dept) ? dept : null;

        public static string GetName(int id) => ById.TryGetValue(id, out var dept) ? dept.Name : $"Dept #{id}";

        public static List<SelectOptionDTO> GetOptions(bool valueAsName = false) =>
            AllDepartments
                .Select(d => new SelectOptionDTO
                {
                    Value = valueAsName ? d.Name : d.Id.ToString(),
                    Label = d.Name,
                    Category = "Department"
                })
                .ToList();

        private static List<DepartmentReadDTO> BuildCatalog()
        {
            var type = typeof(DepartmentType);
            var list = new List<DepartmentReadDTO>();

            foreach (var value in Enum.GetValues<DepartmentType>())
            {
                var member = type.GetMember(value.ToString()).FirstOrDefault();
                var display = member?.GetCustomAttribute<DisplayAttribute>();

                list.Add(new DepartmentReadDTO
                {
                    Id = (int)value,
                    Name = display?.Name ?? value.ToString(),
                    Description = display?.Description ?? string.Empty
                });
            }

            return list;
        }
    }
}
