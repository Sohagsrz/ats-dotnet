using HireFlow.BLL.Repository.HiringManager;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Xunit;

namespace HireFlow.Tests
{
    public class InterviewConflictTests
    {
        private static AppDbContext GetDatabase()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task HasConflictAsync_ShouldReturnTrue_WhenInterviewerTimeOverlaps()
        {
            using var context = GetDatabase();

            context.Interviews.Add(new Interview
            {
                JobApplicationId = 1,
                InterviewerId = "HM001",
                ScheduledDate = new DateTime(2027, 1, 5),
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 0, 0),
                Mode = "Online",
                Status = "Scheduled"
            });

            await context.SaveChangesAsync();

            var service = new InterviewService(context);
            var result = await service.HasConflictAsync(
                2,
                "HM001",
                new DateTime(2027, 1, 5),
                new TimeSpan(9, 30, 0),
                new TimeSpan(10, 30, 0));

            Assert.True(result);
        }

        [Fact]
        public async Task HasConflictAsync_ShouldReturnFalse_WhenThereIsNoOverlap()
        {
            using var context = GetDatabase();

            context.Interviews.Add(new Interview
            {
                JobApplicationId = 1,
                InterviewerId = "HM001",
                ScheduledDate = new DateTime(2027, 1, 5),
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 0, 0),
                Mode = "Online",
                Status = "Scheduled"
            });

            await context.SaveChangesAsync();

            var service = new InterviewService(context);
            var result = await service.HasConflictAsync(
                2,
                "HM002",
                new DateTime(2027, 1, 5),
                new TimeSpan(10, 0, 0),
                new TimeSpan(11, 0, 0));

            Assert.False(result);
        }
    }
}
