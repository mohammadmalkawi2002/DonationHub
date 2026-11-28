using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Common.Options;
using DonationHub.Application.Features.Campaigns.Commands.Create;
using DonationHub.Domain.Entities.Campaigns;
using DonationHub.Domain.Entities.Categories;
using DonationHub.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Application
{
    public class CreateCampaignCommandHandlerTests
    {
        private readonly Mock<IGenericRepository<Campaign>> _campaignRepository = new();
        private readonly Mock<ICategoryRepository> _categoryRepository = new();
        private readonly Mock<ICurrentUser> _currentUser = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<ILogger<CreateCampaignCommandHandler>> _logger = new();

        private readonly FakeTimeProvider _timeProvider =
            new(new DateTimeOffset(2026, 11, 27, 10, 0, 0, TimeSpan.Zero));
            private readonly IOptions<DonationOptions> _donationOptions =
        Options.Create(new DonationOptions());

        public CreateCampaignCommandHandlerTests()
        {
            _currentUser.Setup(x => x.IsAuthenticated).Returns(true);

            _currentUser.Setup(x => x.UserId)
                .Returns(Guid.CreateVersion7());
        }

        private CreateCampaignCommandHandler CreateHandler() =>
            new(
                _campaignRepository.Object,
                _categoryRepository.Object,
                _currentUser.Object,
                _donationOptions,
                _timeProvider,
                _unitOfWork.Object,
                _logger.Object);

        private static CreateCampaignCommand ValidCommand() =>
      new(
          TitleAr: "حملة الشتاء",
          TitleEn: "Winter Campaign",
          DescriptionAr: "وصف الحملة",
          DescriptionEn: "Campaign Description",
          GoalAmount: 5_000m,
          EndDate: new DateTimeOffset(2026, 12, 31, 0, 0, 0, TimeSpan.Zero),
          CategoryId: Guid.CreateVersion7(),
          BannerFileName: null);

        private void SetupCategory(bool exists)
        {
            _categoryRepository
                .Setup(repository => repository.GetCategoryNamesAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(
                    exists
                        ? ("التبرعات", "Donations")
                        : ((string NameAr, string NameEn)?)null);
        }

        [Fact]
        public async Task Handle_UnknownCategory_ReturnsNotFound_AndNeverSaves() 
        {
            //Arrange:
            SetupCategory(false);
            //Act:
            var result = await CreateHandler()
                .Handle(ValidCommand(), CancellationToken.None);

            //Assert:

            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CategoryErrors.NotFound);

            _campaignRepository.Verify(
          repository => repository.AddAsync(
              It.IsAny<Campaign>(),
              It.IsAny<CancellationToken>()),
          Times.Never);

            _unitOfWork.Verify(
                unitOfWork => unitOfWork.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Never);

        }

        [Fact]
        public async Task Handle_ValidCommand_AddsCampaign_AndSavesOnce() 
        {
            //Arrange:
            SetupCategory(true);

            //Act:
            var result = await CreateHandler()
                .Handle(ValidCommand(), CancellationToken.None);

            //Assert:

            result.IsSuccess.Should().BeTrue();
            result.Value.Status.Should().Be(CampaignStatus.Active);
            result.Value.RaisedAmount.Should().Be(0);
            result.Value.Currency.Should().Be("USD");


            //Times.Once:meeans=> check if the method call one time only:
            _campaignRepository.Verify(
                repository => repository.AddAsync(
                    It.IsAny<Campaign>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);

            _unitOfWork.Verify(
                unitOfWork => unitOfWork.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task Handle_EndDateBeforeFakeNow_ReturnsEndDateInPast_AndNeverSaves()
        {
            // Arrange
            SetupCategory(true);

            //why with: beacause my command is record so its create a copy from validcommand and add only enddate 
            var command = ValidCommand() with
            {
                EndDate = _timeProvider.GetUtcNow().AddDays(-1)
            };

            // Act
            var result = await CreateHandler().Handle(
                command,
                CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CampaignErrors.EndDateInPast);

            _campaignRepository.Verify(
                repository => repository.AddAsync(
                    It.IsAny<Campaign>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);

            _unitOfWork.Verify(
                unitOfWork => unitOfWork.SaveChangesAsync(
                    It.IsAny<CancellationToken>()),
                Times.Never);
        }

    }
}
