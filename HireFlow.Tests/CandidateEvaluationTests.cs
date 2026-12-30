using HireFlow.BLL.Repository.HiringManager;
using HireFlow.DAL.EF;
using Microsoft.EntityFrameworkCore;
using System;
using Xunit;

namespace HireFlow.Tests
{
    public class CandidateEvaluationTests
    {
        private static CandidateEvaluationService GetService()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new AppDbContext(options);
            return new CandidateEvaluationService(context);
        }

        [Fact]
        public void CalculateOverallScore_ShouldReturnCorrectAverage()
        {
            var service = GetService();
            var result = service.CalculateOverallScore(5, 4, 5, 4);
            Assert.Equal(4.5, result);
        }

        [Fact]
        public void GetRecommendation_ShouldReturnStrongHire_WhenScoreIsAboveOrEqualTo45()
        {
            var service = GetService();
            Assert.Equal("Strong Hire", service.GetRecommendation(4.5));
        }

        [Fact]
        public void GetRecommendation_ShouldReturnHire_WhenScoreIsAboveOrEqualTo35()
        {
            var service = GetService();
            Assert.Equal("Hire", service.GetRecommendation(3.5));
        }

        [Fact]
        public void GetRecommendation_ShouldReturnHold_WhenScoreIsAboveOrEqualTo25()
        {
            var service = GetService();
            Assert.Equal("Hold", service.GetRecommendation(2.5));
        }

        [Fact]
        public void GetRecommendation_ShouldReturnReject_WhenScoreIsBelow25()
        {
            var service = GetService();
            Assert.Equal("Reject", service.GetRecommendation(2.0));
        }
    }
}
