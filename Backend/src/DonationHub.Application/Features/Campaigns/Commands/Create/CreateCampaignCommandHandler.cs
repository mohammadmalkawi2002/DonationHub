using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Common.Options;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using DonationHub.Domain.Entities.Categories;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Create
{
    public sealed class CreateCampaignCommandHandler (
        IGenericRepository<Campaign> campaignRepository,
         ICategoryRepository categoryRepository,
          ICurrentUser currentUser,
          IOptions<DonationOptions> donationOptions,
          TimeProvider timeProvider,
        IUnitOfWork unitOfWork,
        ILogger<CreateCampaignCommandHandler> logger)
        : IRequestHandler<CreateCampaignCommand, Result<AdminCampaignDetailsDto>>
    {

        private readonly DonationOptions _donationOptions = donationOptions.Value;
        public async Task<Result<AdminCampaignDetailsDto>> Handle(CreateCampaignCommand request, CancellationToken cancellationToken)
        {
            // 1. Ensure the current user is authenticated.
            var createdByUserId = currentUser.UserId;

            //Addition check maybe should delete:
            if (!currentUser.IsAuthenticated || createdByUserId is null)
            {
                return Result<AdminCampaignDetailsDto>.Failure(
                     Error.Unauthorized(
                         "Auth.Unauthorized",
                         "Authentication is required."));
            }

            // 2. Retrieve category names and verify that the category exists in one db query => rather than check if category exist then another query to get the names.
            var categoryNames = await categoryRepository.GetCategoryNamesAsync(request.CategoryId, cancellationToken);
                

            if (categoryNames is null)
            {
                logger.LogWarning("Campaign creation failed because category {CategoryId} was not found.",request.CategoryId);
                return Result<AdminCampaignDetailsDto>.Failure(CategoryErrors.NotFound);
            }

            // 3. Create the campaign through the Domain.

            var campaignResult = Campaign.Create(
                titleAr: request.TitleAr,
                titleEn: request.TitleEn,
                descriptionAr: request.DescriptionAr,
                descriptionEn: request.DescriptionEn,
                goalAmount: request.GoalAmount,
                currency: _donationOptions.DefaultCurrency,
                endDate: request.EndDate,
                categoryId: request.CategoryId,
                createdByUserId: createdByUserId.Value,
                nowUtc: timeProvider.GetUtcNow(),
                bannerFileName: request.BannerFileName);

            if (campaignResult.IsError)
            {
                return Result<AdminCampaignDetailsDto>.Failure(
                    campaignResult.Errors);
            }

            // 4. Add and save the campaign.
            var campaign = campaignResult.Value;

            await campaignRepository.AddAsync(campaign, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            // 5. Log successful campaign creation.
            logger.LogInformation(
                "Campaign created successfully. CampaignId: {CampaignId}",
                campaign.Id);

            // 6. Build the response.
            var response = new AdminCampaignDetailsDto(
                Id: campaign.Id,
                TitleAr: campaign.TitleAr,
                TitleEn: campaign.TitleEn,
                DescriptionAr: campaign.DescriptionAr,
                DescriptionEn: campaign.DescriptionEn,
                GoalAmount: campaign.GoalAmount.Amount,
                RaisedAmount: campaign.RaisedAmount.Amount,
                Currency: campaign.GoalAmount.Currency,
                EndDate: campaign.EndDate,
                CreatedAtUtc: campaign.CreatedAtUtc,
                UpdatedAtUtc: campaign.UpdatedAtUtc,
                CategoryId: campaign.CategoryId,
                CategoryNameAr:categoryNames.Value.NameAr ,
                CategoryNameEn: categoryNames.Value.NameEn,
                BannerFileName: campaign.BannerFileName,
                Status: campaign.Status,
                CreatedByUserId: campaign.CreatedByUserId,
                RowVersion: campaign.RowVersion);

            return Result<AdminCampaignDetailsDto>.Success(response);

        }
    }
}
