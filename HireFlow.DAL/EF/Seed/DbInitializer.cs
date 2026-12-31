using HireFlow.Common.Enums;
using HireFlow.DAL.EF.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HireFlow.DAL.EF.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        foreach (var roleName in UserRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        await EnsureUserAsync(userManager, "admin-user-1", "admin@hireflow.local", "Sohag (Admin)", "Admin@123!", UserRoles.Admin);
        await EnsureUserAsync(userManager, "recruiter-user-1", "recruiter@hireflow.local", "Nirzor (Recruiter)", "Recruiter@123!", UserRoles.Recruiter);
        await EnsureUserAsync(userManager, "hm-user-1", "hm@hireflow.local", "Jannatul (Hiring Manager)", "Manager@123!", UserRoles.HiringManager);
        await EnsureUserAsync(userManager, "applicant-user-1", "applicant@hireflow.local", "Zubayer (Applicant)", "Applicant@123!", UserRoles.Applicant);
        await EnsureUserAsync(userManager, "applicant-sohag-1", "sohag@hireflow.local", "Md Sohag Islam", "Applicant@123!", UserRoles.Applicant);

        // Ensure seeded candidate users have Applicant role if they have no roles yet
        var users = await userManager.Users.ToListAsync();
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            if (roles.Count == 0)
            {
                await userManager.AddToRoleAsync(user, UserRoles.Applicant);
            }
        }

        if (!await context.Departments.AnyAsync())
        {
            context.Departments.AddRange(
                new Department { Name = "Engineering", Description = "Software development, architecture, and QA" },
                new Department { Name = "Product", Description = "Product management and UX design" },
                new Department { Name = "People & HR", Description = "Talent acquisition and people operations" },
                new Department { Name = "Data & AI", Description = "Data engineering, analytics, and machine learning" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Skills.AnyAsync())
        {
            context.Skills.AddRange(
                new Skill { Name = "C#", Category = "Backend" },
                new Skill { Name = "ASP.NET Core", Category = "Backend" },
                new Skill { Name = "Entity Framework Core", Category = "Database" },
                new Skill { Name = "SQL Server", Category = "Database" },
                new Skill { Name = "Tailwind CSS", Category = "Frontend" },
                new Skill { Name = "Docker", Category = "DevOps" }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.SystemSettings.AnyAsync())
        {
            context.SystemSettings.AddRange(
                new SystemSetting { Key = "PlatformName", Value = "HireFlow ATS", Description = "Display name shown across the portal" },
                new SystemSetting { Key = "SupportEmail", Value = "support@hireflow.local", Description = "Admin support contact email" },
                new SystemSetting { Key = "AllowPublicRegistration", Value = "true", Description = "Allow new applicants to self-register" },
                new SystemSetting { Key = "MaxResumeSizeMb", Value = "5", Description = "Maximum resume upload size in MB" },
                new SystemSetting { Key = "AIProviderEnabled", Value = "true", Description = "Enable AI profile summary and skill-gap analysis" },
                new SystemSetting { Key = "GeminiModel", Value = "gemini-2.5-flash-lite", Description = "Default Gemini model for shared AI service" }
            );
            await context.SaveChangesAsync();
        }

        var sohagUser = await userManager.FindByEmailAsync("sohag@hireflow.local");
        if (sohagUser != null && !await context.CandidateProfiles.AnyAsync(p => p.UserId == sohagUser.Id))
        {
            var now = DateTime.UtcNow;
            var sohagProfile = new CandidateProfile
            {
                UserId = sohagUser.Id,
                Phone = "+8801715667788",
                BirthDate = new DateTime(2000, 7, 15),
                Address = "House 19, Road 11, Uttara Sector 7, Dhaka 1230",
                ExperienceYears = 2,
                ProfilePhotoPath = "/uploads/photos/profilephoto_sohag_20261231_000000.png",
                PortfolioUrl = "https://mdsohagislam.dev",
                LinkedInUrl = "https://linkedin.com/in/md-sohag-islam",
                ProfileSummary = "Full-stack .NET engineer experienced in ASP.NET Core Web API, Entity Framework Core, SQL Server, and modern web applications.",
                SummaryGeneratedAt = now,
                UpdatedAt = now,
                OtherLinks = new List<CandidateLink>
                {
                    new CandidateLink
                    {
                        Name = "GitHub",
                        Url = "https://github.com/Sohagsrz"
                    }
                },
                Skills = new List<CandidateSkill>
                {
                    new CandidateSkill { SkillId = 1 },
                    new CandidateSkill { SkillId = 2 },
                    new CandidateSkill { SkillId = 3 },
                    new CandidateSkill { SkillId = 4 },
                    new CandidateSkill { SkillId = 6 }
                },
                Projects = new List<CandidateProject>
                {
                    new CandidateProject
                    {
                        Name = "HireFlow Enterprise ATS & Admin Console",
                        Description = "Built role-based authentication, JWT and cookie security, audit logging, and hiring analytics dashboards with ASP.NET Core and EF Core."
                    },
                    new CandidateProject
                    {
                        Name = "Dhaka Metro Ticketing & Wallet API",
                        Description = "Developed a commuter pass recharge and trip validation REST API using ASP.NET Core Web API, SQL Server, and React."
                    }
                },
                Education = new List<CandidateEducation>
                {
                    new CandidateEducation
                    {
                        DegreeName = "B.Sc. in Computer Science & Engineering",
                        Institution = "American International University-Bangladesh (AIUB)",
                        Result = "CGPA 3.85/4.00",
                        PassingYear = 2024,
                        Duration = "4 years"
                    }
                },
                Certifications = new List<CandidateCertification>
                {
                    new CandidateCertification
                    {
                        Name = "Microsoft Certified: Azure Developer Associate (AZ-204)",
                        Provider = "Microsoft",
                        VerificationLink = "https://learn.microsoft.com/en-us/credentials/certifications/azure-developer/"
                    }
                },
                Activities = new List<CandidateActivity>
                {
                    new CandidateActivity
                    {
                        Description = "Mentored student developers in backend architecture, ASP.NET Core Web APIs, and relational database design workshops."
                    }
                }
            };

            context.CandidateProfiles.Add(sohagProfile);
            await context.SaveChangesAsync();
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string id,
        string email,
        string fullName,
        string password,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                Id = id,
                UserName = email,
                Email = email,
                NormalizedUserName = email.ToUpperInvariant(),
                NormalizedEmail = email.ToUpperInvariant(),
                FullName = fullName,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded) return;
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
