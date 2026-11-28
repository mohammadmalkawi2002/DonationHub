using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Common.Options;
using DonationHub.Application.Features.Campaigns.Commands.Update;
using DonationHub.Domain.Entities.Campaigns;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Application
{
    public class UpdateCampaignCommandHandlerTests
    {
        private readonly Mock<IGenericRepository<Campaign>> _campaignRepository = new();
        private readonly Mock<ICategoryRepository> _categoryRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<ILogger<UpdateCampaignCommandHandler>> _logger = new();

        private readonly FakeTimeProvider _timeProvider =
     new(new DateTimeOffset(2026, 11, 27, 10, 0, 0, TimeSpan.Zero));

        private readonly IOptions<DonationOptions> _donationOptions =
            Options.Create(new DonationOptions());

        private UpdateCampaignCommandHandler CreateHandler() => new(
            _donationOptions,
            _campaignRepository.Object,
            _categoryRepository.Object,
            _timeProvider,
            _unitOfWork.Object,
            _logger.Object);

        private static UpdateCampaignCommand ValidCommand(Guid id) =>
     new(
         Id: id,
         TitleAr: "حملة الشتاء",
         TitleEn: "Winter Campaign",
         DescriptionAr: "وصف الحملة",
         DescriptionEn: "Campaign Description",
         GoalAmount: 2_000m,
         EndDate: new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero),
         CategoryId: Guid.CreateVersion7(),
         RowVersion: [0, 0, 0, 0, 0, 0, 0, 1]);

        //We need real campagin from domain to pass it to handler rather than Mock Campaign:
        private Campaign CreateCampaign()
        {
            var now = _timeProvider.GetUtcNow();

            return Campaign.Create(
                titleAr: "حملة الشتاء",
                titleEn: "Winter Campaign",
                descriptionAr: "وصف الحملة",
                descriptionEn: "Campaign Description",
                goalAmount: 1_000m,
                currency: _donationOptions.Value.DefaultCurrency,
                endDate: now.AddDays(30),
                categoryId: Guid.CreateVersion7(),
                createdByUserId: Guid.CreateVersion7(),
                nowUtc: now).Value;
        }


       

        [Fact]
        public async Task Handle_UnknownId_ReturnsCampaignNotFound() 
        {
            // Arrange
            var campaignId = Guid.CreateVersion7();

            _campaignRepository
      .Setup(repository => repository.GetByIdAsync(
          campaignId,
          It.IsAny<CancellationToken>()))
      .ReturnsAsync((Campaign?)null);

            // Act
            var result = await CreateHandler().Handle(ValidCommand(campaignId), CancellationToken.None);
            // Assert
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CampaignErrors.NotFound);

            _unitOfWork.Verify(
                unitOfWork => unitOfWork.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }


        
        [Fact]
        public async Task Handle_ConcurrentUpdate_PropagatesConcurrencyException_AndSetsOriginalRowVersionOnce() 
        {
            // Arrange
            //when need camoagin=> give you an exisiting campagin:
            var campaign = CreateCampaign();
            var command = ValidCommand(campaign.Id) with
            {
                CategoryId = campaign.CategoryId
            };

            _campaignRepository
             .Setup(repository => repository.GetByIdAsync(
               campaign.Id,
               It.IsAny<CancellationToken>()))
                 .ReturnsAsync(campaign);
            //get an exisiting category and return Names:
            _categoryRepository
            .Setup(repository => repository.GetCategoryNamesAsync(
                command.CategoryId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            ((string NameAr, string NameEn)?)("التبرعات", "Donations"));

            _unitOfWork.Setup(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateConcurrencyException("The campaign was modified by another request."));

            // Act:
            Func<Task> act = () => CreateHandler().Handle(command, CancellationToken.None);

            // Assert:
            //  the Handler does not catch DbUpdateConcurrencyException.
            // The exception is intentionally propagated to GlobalExceptionHandler,
            // which maps campaign concurrency conflicts to HTTP 409 Conflict.

            await act.Should().ThrowAsync<DbUpdateConcurrencyException>();

            // Verify that the original RowVersion from the request is applied before saving.
            _campaignRepository.Verify(
       repository => repository.SetOriginalValue(
           campaign,
           It.IsAny<System.Linq.Expressions.Expression<Func<Campaign, byte[]>>>(),
           It.IsAny<byte[]>()),
       Times.Once);

            _unitOfWork.Verify(
                unitOfWork => unitOfWork.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

    }
}
