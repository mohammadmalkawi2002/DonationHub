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

namespace DonationHub.Application.Features.Campaigns.Commands.Update
{
    public sealed class UpdateCampaignCommandHandler (
        IOptions<DonationOptions> options,
        IGenericRepository<Campaign> campaigns,
        ICategoryRepository categories,
        TimeProvider timeProvider,
        IUnitOfWork unitOfWork,
        ICampaignAccessChecker campaignAccessChecker,
        ILogger<UpdateCampaignCommandHandler> logger)
        : IRequestHandler<UpdateCampaignCommand, Result<AdminCampaignDetailsDto>>
    {
        private readonly DonationOptions donationOptions = options.Value;
        public async Task<Result<AdminCampaignDetailsDto>> Handle(UpdateCampaignCommand request, CancellationToken cancellationToken)
        {
            //1. Get Campaign :
            var campaign = await campaigns.GetByIdAsync(request.Id, cancellationToken);

            if(campaign is null)
            {
                logger.LogWarning("Campaign  {CampaignId} not found for update.", request.Id);
                return Result<AdminCampaignDetailsDto>.Failure(CampaignErrors.NotFound);
            }

            //2. Check if the user is allowed to update the campaign(ownership check).
            var isAllowed = await campaignAccessChecker.CanManageAsync(campaign, cancellationToken);

            if (!isAllowed)
            {
                logger.LogWarning("User is not allowed to update campaign {CampaignId}.", request.Id);
                return Result<AdminCampaignDetailsDto>.Failure(CampaignErrors.NotFound);
            }

            //3. Retrieve category names and verify that the category exists in one db query => rather than check if category exist then another query to get the names.
            var categoryNames = await categories.GetCategoryNamesAsync(request.CategoryId, cancellationToken);

            if (categoryNames is null)
            {
                logger.LogWarning(
                    "Campaign update failed. Category {CategoryId} was not found.",
                    request.CategoryId);

                return Result<AdminCampaignDetailsDto>.Failure(CategoryErrors.NotFound);
            }

            // 4. Update the campaign through the Domain.
            var now = timeProvider.GetUtcNow();
            var updateResult = campaign.Update(
                request.TitleAr,
                request.TitleEn,
                request.DescriptionAr,
                request.DescriptionEn,
                request.GoalAmount,
                donationOptions.DefaultCurrency,
                request.EndDate,
                request.CategoryId,
                now);


            if (updateResult.IsError)
                return Result<AdminCampaignDetailsDto>.Failure(updateResult.Errors);

            // 5. Set Original RowVersion value come from request:
            campaigns.SetOriginalValue(campaign, c => c.RowVersion, request.RowVersion);

            //6. save
            await unitOfWork.SaveChangesAsync(cancellationToken);

            //7. build response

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
                CategoryNameAr: categoryNames.Value.NameAr,
                CategoryNameEn: categoryNames.Value.NameEn,
                BannerFileName: campaign.BannerFileName,
                Status: campaign.Status,
                CreatedByUserId: campaign.CreatedByUserId,
                RowVersion: campaign.RowVersion);

            logger.LogInformation("Campaign {CampaignId} Updated successfully .",campaign.Id);
            return Result<AdminCampaignDetailsDto>.Success(response);
        }
    }
}
