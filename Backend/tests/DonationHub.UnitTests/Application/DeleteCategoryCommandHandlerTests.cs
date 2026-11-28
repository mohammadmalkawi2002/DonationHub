using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.Categories.Commands.Delete;
using DonationHub.Domain.Entities.Campaigns;
using DonationHub.Domain.Entities.Categories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DonationHub.UnitTests.Application
{
    public class DeleteCategoryCommandHandlerTests
    {
        //Category rule: deleting a category that has campaigns returns Category.HasCampaigns:
        private readonly Mock<IGenericRepository<Category>> _categoryRepository = new();
        private readonly Mock<IGenericRepository<Campaign>> _campaignRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<ILogger<DeleteCategoryCommandHandler>> _logger = new();

        [Fact]
        public async Task Handle_CategoryHasCampaigns_ReturnsHasCampaigns_AndDoesNotRemove()
        {

            // Arrange
            var category = Category.Create(
                "التعليم",
                "Education",
                null,
                null,
                new DateTimeOffset(2026, 11, 28, 10, 0, 0, TimeSpan.Zero)).Value;

            _categoryRepository
         .Setup(x => x.GetByIdAsync(
             category.Id,
             It.IsAny<CancellationToken>()))
         .ReturnsAsync(category);

            //mock that has a cmapign:
            _campaignRepository
            .Setup(x => x.ExistsAsync(
                It.IsAny<Expression<Func<Campaign, bool>>>(),
                It.IsAny<CancellationToken>(),
                true))
            .ReturnsAsync(true);

            var handler = new DeleteCategoryCommandHandler(
          _categoryRepository.Object,
          _campaignRepository.Object,
          _unitOfWork.Object,
          _logger.Object);

            var command = new DeleteCategoryCommand(category.Id);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            result.IsError.Should().BeTrue();
            result.TopError.Should().Be(CategoryErrors.HasCampaigns);

            _categoryRepository.Verify(
                x => x.Remove(It.IsAny<Category>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never);
        }
        }
}
