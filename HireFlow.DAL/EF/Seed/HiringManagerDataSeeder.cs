using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace HireFlow.DAL.EF.Seed
{
    public static class HiringManagerDataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Interview>().HasData(
                new Interview
                {
                    Id = 1,
                    JobApplicationId = 1,
                    InterviewerId = "Mahmudul Hasan (Engineering Lead)",
                    ScheduledDate = new DateTime(2027, 1, 5),
                    StartTime = new TimeSpan(11, 0, 0),
                    EndTime = new TimeSpan(12, 0, 0),
                    Mode = "Online",
                    MeetingLinkOrLocation = "https://meet.google.com/hireflow-bd-dotnet",
                    Status = "Scheduled",
                    Notes = "Technical system design and ASP.NET Core Web API discussion.",
                    CreatedAt = new DateTime(2026, 12, 26, 10, 0, 0, DateTimeKind.Utc)
                },
                new Interview
                {
                    Id = 2,
                    JobApplicationId = 3,
                    InterviewerId = "Sadia Afrin (Senior Backend Engineer)",
                    ScheduledDate = new DateTime(2027, 1, 8),
                    StartTime = new TimeSpan(15, 0, 0),
                    EndTime = new TimeSpan(15, 45, 0),
                    Mode = "Onsite",
                    MeetingLinkOrLocation = "Level 6, Navana Tower, Gulshan-1, Dhaka",
                    Status = "Scheduled",
                    Notes = "Please bring your university transcript and a valid photo ID.",
                    CreatedAt = new DateTime(2026, 12, 26, 11, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
