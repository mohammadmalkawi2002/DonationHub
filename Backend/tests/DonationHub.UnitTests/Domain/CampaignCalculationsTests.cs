using DonationHub.Domain.Entities.Campaigns;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Domain
{
    //Static methods، [Theory]، Edge Cases
    public class CampaignCalculationsTests
    {
        [Theory]
        [InlineData(250, 1000, 25)]
        [InlineData(500, 1000, 50)]
        [InlineData(750, 1000, 75)]
        [InlineData(1, 3, 33.33)]
        public void ProgressPercent_NormalAmounts_ReturnsCorrectPercentage(decimal raisedAmount, decimal goalAmount, decimal expected)
        {
            //Arrange:

            //Act:
            var result = CampaignCalculations.ProgressPercent(raisedAmount, goalAmount);

            //Assert
            result.Should().Be(expected);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void ProgressPercent_NonPositiveGoal_ReturnsZero(
        decimal goalAmount)
        {
            //Arrange
            const decimal raisedAmount = 100;

            //Act:
            var result = CampaignCalculations.ProgressPercent(raisedAmount, goalAmount);
            //Assert:
            result.Should().Be(0);

        }

        [Theory]
        [InlineData(1000, 1000)]
        [InlineData(1200, 1000)]
        public void ProgressPercent_PercentageReachesOrExceeds100_Returns100(
            decimal raisedAmount,
            decimal goalAmount)
        {
            //Arrange:

            //Act:
            var result = CampaignCalculations.ProgressPercent(raisedAmount, goalAmount);
            //Assert:
            result.Should().Be(100);
        }




        [Theory]
        [InlineData(3, 3)]
        [InlineData(1.5, 2)]
        [InlineData(0.25, 1)]
        [InlineData(0.006944444, 1)]
        public void DaysLeft_PositiveRemainingTime_ReturnsRoundedUpDays(double remainingDays, int expected) 
        {
            // Arrange
            var nowUtc = new DateTimeOffset(
                2026, 11, 26, 10, 0, 0, TimeSpan.Zero);

            var endDate = nowUtc.AddDays(remainingDays);

            //Act:
            var result = CampaignCalculations.DaysLeft(endDate, nowUtc);

            //Assert:
            result.Should().Be(expected);


        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DaysLeft_ZeroOrNegativeRemainingTime_ReturnsZero(double remainingDays) 
        {
            //Arrange:

            var nowUtc = new DateTimeOffset(2026, 11, 26, 10, 0, 0, TimeSpan.Zero);

            var endDate = nowUtc.AddDays(remainingDays);
            //Act:
            var result = CampaignCalculations.DaysLeft(endDate, nowUtc);
            //Assert
            result.Should().Be(0);
        }

    }
}


