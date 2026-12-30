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

        const string adminEmail = "admin@hireflow.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                Id = "admin-user-1",
                UserName = adminEmail,
                Email = adminEmail,
                NormalizedUserName = adminEmail.ToUpperInvariant(),
                NormalizedEmail = adminEmail.ToUpperInvariant(),
                FullName = "Sohag (Admin)",
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, UserRoles.Admin);
            }
        }
        else if (!await userManager.IsInRoleAsync(adminUser, UserRoles.Admin))
        {
            await userManager.AddToRoleAsync(adminUser, UserRoles.Admin);
        }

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
    }
}
