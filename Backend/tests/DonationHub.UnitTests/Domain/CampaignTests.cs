using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using DonationHub.Domain.Entities.Categories;
using DonationHub.Domain.Entities.Donations;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace DonationHub.UnitTests.Domain
{
    public class CampaignTests
    {
        private static readonly DateTimeOffset Now =
       new(2026, 11, 27, 10, 0, 0, TimeSpan.Zero);
        private static Campaign NewCampaign(
            decimal goal = 1_000m,
            int daysToEnd = 30)
        {
            return Campaign.Create(
                titleAr: "حملة",
                titleEn: "Campaign",
                descriptionAr: "وصف",
                descriptionEn: "Description",
                goalAmount: goal,
                currency: "USD",
                endDate: Now.AddDays(daysToEnd),
                categoryId: Guid.CreateVersion7(),
                createdByUserId: Guid.CreateVersion7(),
                nowUtc: Now).Value;
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-100)]
        public void Create_ZeroOrNegativeGoalAmount_ReturnsGoalAmountMustBePositive(decimal goalAmount)
        {
            //Arrange:
            var endDate = Now.AddDays(10);//end=2026-12-07 10.0.0
                                          // Act           
            var result = Campaign.Create(
                "حملة",
                "Campaign",
                "وصف",
                "Description",
                goalAmount,
                "USD",
                endDate,
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                Now);

            //Assert:

            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CampaignErrors.GoalAmountMustBePositive);

        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public void Create_WithEndDateInPast_ReturnsEndDateInPast(int daysOffset)
        {
            //Arrange:
            var endDate = Now.AddDays(daysOffset);//2026 11 26 10 0 0 0

            //Act:
            var result = Campaign.Create(
              "حملة",
              "Campaign",
              "وصف",
              "Description",
              1_000m,
              "USD",
              endDate,
              Guid.CreateVersion7(),
              Guid.CreateVersion7(),
              Now);

            // Assert
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CampaignErrors.EndDateInPast);

        }

        [Fact]
        public void Create_ValidData_ReturnsActiveCampaignWithZeroRaisedAmount()
        {
            //Arrange:
            var endDate = Now.AddDays(10);
            // Act           
            var result = Campaign.Create(
                "حملة",
                "Campaign",
                "وصف",
                "Description",
                1_000m,
                "USD",
                endDate,
                Guid.CreateVersion7(),
                Guid.CreateVersion7(),
                Now);
            //Assert:
            result.IsSuccess.Should().BeTrue();
            result.Value.Status.Should().Be(CampaignStatus.Active);
            result.Value.RaisedAmount.Amount.Should().Be(0);
            result.Value.RaisedAmount.Currency.Should().Be("USD");

        }

        [Fact]
        public void Update_GoalBelowRaised_ReturnsGoalBelowRaised()
        {

            // Arrange
            var campaign = NewCampaign(goal: 1_000m);
            //now the goal=1000 ,raised= 0
            var donationAmount = Money.Create(600m, "USD").Value;
            var donation = Donation.Create(campaign, Guid.CreateVersion7(), donationAmount, 1m, 10_000m, Now).Value;

            donation.MarkAsSucceeded(campaign, Now);

            //Act:
            var result = campaign.Update(
                "Campaign", "Campaign", "Description", "Description",
                500m, "USD", campaign.EndDate, campaign.CategoryId, Now);
            //Assert:
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CampaignErrors.GoalBelowRaised);
            campaign.GoalAmount.Amount.Should().Be(1_000m);//must No change
            
        }

        [Fact]
        public void Update_WhenCampaignExpired_ReturnsNotActive()
        {
            //Arrange:
            var campaign = NewCampaign(daysToEnd: 1);//end date after one day of now end=2026/11/28 
            //the campaign still active
            var later = Now.AddDays(2);
            // now it should expired
            campaign.TryMarkExpired(later);

            //Act:
            var result = campaign.Update(
                "Campaign",
                "Campaign",
                "Description",
                "Description",
                1_000m,
                "USD",
                later.AddDays(10),
                campaign.CategoryId,
                later);

            //Assert:
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CampaignErrors.NotActive);


        }
        [Fact]
        public void SucceededDonation_ReachingGoal_CompletesCampaign()
        {
            var campaign = NewCampaign(goal: 100m);

            var amount = Money.Create(100m, "USD").Value;

            var donation = Donation.Create(
                campaign,
                Guid.CreateVersion7(),
                amount,
                1m,
                10_000m,
                Now).Value;

            donation.MarkAsSucceeded(campaign, Now);

            campaign.Status.Should().Be(CampaignStatus.Completed);
            campaign.RaisedAmount.Amount.Should().Be(100m);
        }
    }
    }


