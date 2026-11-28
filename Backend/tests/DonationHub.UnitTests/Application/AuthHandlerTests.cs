using DonationHub.Application.Common.ApplicationErrors;
using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.SecurityManager.Authentication.Commands.Login;
using DonationHub.Application.Features.SecurityManager.Authentication.DTOs;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Identity;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.UnitTests.Application
{
    public class AuthHandlerTests
    {
        //create all dependencies we need:
        private readonly Mock<IIdentityService> _identityService = new();
        private readonly Mock<ITokenService> _tokenService = new();
        private readonly Mock<IGenericRepository<RefreshToken>> _refreshTokenRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();


        [Fact]
        public async Task Handle_InvalidCredentials_ReturnsIdentityErrors_AndDoesNotGenerateTokens() 
        {
            // Arrange
            _identityService
                .Setup(x => x.ValidateCredentialsAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IdentityUserDto>.Failure(AuthErrors.InvalidCredentials));

            var handler = new LoginCommandHandler(
                _identityService.Object,
                _tokenService.Object,
                _refreshTokenRepository.Object,
                _unitOfWork.Object,
                TimeProvider.System);

            var command = new LoginCommand(
                Email: "unknown@test.com",
                Password: "WrongPassword123");

            // Act
            var result = await handler.Handle(command, CancellationToken.None);


            // Assert
            result.IsError.Should().BeTrue();
            result.Errors.Should().Contain(AuthErrors.InvalidCredentials);

            _tokenService.Verify(
                x => x.GenerateAccessToken(
                    It.IsAny<IdentityUserDto>(),
                    It.IsAny<IEnumerable<string>>()),
                Times.Never);

            _tokenService.Verify(
                x => x.GenerateRefreshToken(),
                Times.Never);

            _refreshTokenRepository.Verify(
                x => x.AddAsync(
                    It.IsAny<RefreshToken>(),
                    It.IsAny<CancellationToken>()),
                Times.Never);

            _unitOfWork.Verify(
                x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
                Times.Never);



        }

        [Fact]
        public async Task Handle_UnknownEmailAndWrongPassword_ReturnSameGenericError()
        {
            // Arrange
            _identityService
                .Setup(x => x.ValidateCredentialsAsync(
                    "ghost@test.com",
                    "Whatever123",
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IdentityUserDto>.Failure(AuthErrors.InvalidCredentials));

            _identityService
                .Setup(x => x.ValidateCredentialsAsync(
                    "donor@test.com",
                    "Wrong1234",
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(Result<IdentityUserDto>.Failure(AuthErrors.InvalidCredentials));

            var handler = new LoginCommandHandler(
      _identityService.Object,
      _tokenService.Object,
      _refreshTokenRepository.Object,
      _unitOfWork.Object,
      TimeProvider.System);

            // Act
            var unknownEmail = await handler.Handle(
                new LoginCommand("ghost@test.com", "Whatever123"),
                CancellationToken.None);

            var wrongPassword = await handler.Handle(
                new LoginCommand("donor@test.com", "Wrong1234"),
                CancellationToken.None);

            // Assert
            unknownEmail.TopError.Should().Be(AuthErrors.InvalidCredentials);
            wrongPassword.TopError.Should().Be(unknownEmail.TopError);

            _tokenService.Verify(
                x => x.GenerateAccessToken(
                    It.IsAny<IdentityUserDto>(),
                    It.IsAny<IEnumerable<string>>()),
                Times.Never);

            _tokenService.Verify(
                x => x.GenerateRefreshToken(),
                Times.Never);


        }
    }
}
