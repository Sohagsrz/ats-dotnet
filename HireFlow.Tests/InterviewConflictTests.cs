using HireFlow.BLL.Services.Implementations;
using HireFlow.DAL.EF;
using HireFlow.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HireFlow.Tests;

public class InterviewConflictTests
{
    private HireFlowDbContext GetDatabase()
    {
        var options = new DbContextOptionsBuilder<HireFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new HireFlowDbContext(options);
    }

    [Fact]
    public async Task HasConflictAsync_ShouldReturnTrue_WhenInterviewerTimeOverlaps()
    {
        // Arrange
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

        // Act
        var result = await service.HasConflictAsync(
            2,
            "HM001",
            new DateTime(2027, 1, 5),
            new TimeSpan(9, 30, 0),
            new TimeSpan(10, 30, 0));

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task HasConflictAsync_ShouldReturnFalse_WhenThereIsNoOverlap()
    {
        // Arrange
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

        // Act
        var result = await service.HasConflictAsync(
            2,
            "HM002",
            new DateTime(2027, 1, 5),
            new TimeSpan(10, 0, 0),
            new TimeSpan(11, 0, 0));

        // Assert
        Assert.False(result);
    }
}