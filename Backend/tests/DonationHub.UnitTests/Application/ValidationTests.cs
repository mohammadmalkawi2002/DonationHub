using DonationHub.Application.Common.Behaviours;
using DonationHub.Application.Features.Campaigns.Commands.Create;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Application.Features.SecurityManager.Authentication.Commands.Register;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using FluentAssertions;
using FluentValidation.TestHelper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Application
{
    public class ValidationTests
    {
        //createCampaignValidator:

        
        private static readonly CreateCampaignCommand ValidCommand =
            new(
                "حملة",
                "Campaign",
                "وصف",
                "Description",
                1_000m,
                new DateTimeOffset(2026, 12, 27, 0, 0, 0, TimeSpan.Zero),
                Guid.CreateVersion7(),
                null);
       
            
           [Fact]
        public void CreateCampaignValidator_WithMissingTitles_NonPositiveGoal_AndEmptyCategory_Rejected() 
        {
            var command = ValidCommand with 
            {
                TitleAr = "", 
                TitleEn = " ",
                GoalAmount = 0, 
                CategoryId = Guid.Empty 
            };

            var result = new CreateCampaignCommandValidator().TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.TitleAr);
            result.ShouldHaveValidationErrorFor(x => x.TitleEn);
            result.ShouldHaveValidationErrorFor(x => x.GoalAmount);
            result.ShouldHaveValidationErrorFor(x => x.CategoryId);
        }

        [Theory]
        [InlineData("Ab1")]          // Fewer than 8 characters
        [InlineData("password123")]  // Missing uppercase letter
        [InlineData("PASSWORD123")]  // Missing lowercase letter
        [InlineData("PasswordABC")]  // Missing digit
        public void RegisterValidator_RejectsWeakPasswords(string password)
        {
            var command = new RegisterCommand(
                Email: "donor_User@test.com",
                Password: password,
                FullName: "Test Donor",
                ConfirmPassword: password,
                PreferredLanguage: "en");

            var result = new RegisterCommandValidator().TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Password);
        }


        [Fact]
        public async Task Handle_InvalidRequest_ReturnsValidationFailure_WithoutCallingHandler() 
        {
            //Arrange:
            var behavior = new ValidationBehavior<
                CreateCampaignCommand,
                Result<AdminCampaignDetailsDto>>
                ([new CreateCampaignCommandValidator()]);
            var handlerCalled = false;
            RequestHandlerDelegate<Result<AdminCampaignDetailsDto>> next = _ =>
            {
                handlerCalled = true;
                return Task.FromResult(
                    Result<AdminCampaignDetailsDto>.Failure(CampaignErrors.NotFound));
            };

            var command = ValidCommand with { TitleEn = "" };
            //Act:
            var result = await behavior.Handle(command, next, CancellationToken.None);
            //Assert:
            handlerCalled.Should().BeFalse();

            result.IsSuccess.Should().BeFalse();

            result.Errors.Should().Contain(error => 
            error.Code == "Validation.Failed" && 
            error.PropertyName == nameof(CreateCampaignCommand.TitleEn));
        }
    }
}
