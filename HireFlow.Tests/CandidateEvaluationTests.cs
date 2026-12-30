using HireFlow.BLL.Services.Implementations;
using HireFlow.DAL.EF;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace HireFlow.Tests;

public class CandidateEvaluationTests
{
    private CandidateEvaluationService GetService()
    {
        var options = new DbContextOptionsBuilder<HireFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new HireFlowDbContext(options);

        return new CandidateEvaluationService(context);
    }

    [Fact]
    public void CalculateOverallScore_ShouldReturnCorrectAverage()
    {
        // Arrange
        var service = GetService();

        // Act
        var result = service.CalculateOverallScore(5, 4, 5, 4);

        // Assert
        Assert.Equal(4.5, result);
    }

    [Fact]
    public void GetRecommendation_ShouldReturnStrongHire_WhenScoreIsAboveOrEqualTo45()
    {
        // Arrange
        var service = GetService();

        // Act
        var result = service.GetRecommendation(4.5);

        // Assert
        Assert.Equal("Strong Hire", result);
    }

    [Fact]
    public void GetRecommendation_ShouldReturnHire_WhenScoreIsAboveOrEqualTo35()
    {
        var service = GetService();

        var result = service.GetRecommendation(3.5);

        Assert.Equal("Hire", result);
    }

    [Fact]
    public void GetRecommendation_ShouldReturnHold_WhenScoreIsAboveOrEqualTo25()
    {
        var service = GetService();

        var result = service.GetRecommendation(2.5);

        Assert.Equal("Hold", result);
    }

    [Fact]
    public void GetRecommendation_ShouldReturnReject_WhenScoreIsBelow25()
    {
        var service = GetService();

        var result = service.GetRecommendation(2.0);

        Assert.Equal("Reject", result);
    }
}