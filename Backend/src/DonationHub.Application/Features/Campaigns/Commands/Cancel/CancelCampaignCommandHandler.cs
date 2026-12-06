using DonationHub.Application.Common.ApplicationErrors;
using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.SecurityManager.Authorization;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Cancel
{
    public sealed class CancelCampaignCommandHandler (
        IGenericRepository<Campaign> Campaigns,
        ICampaignAccessChecker campaignAccessChecker,
        IUnitOfWork unitOfWork,
        ILogger<CancelCampaignCommandHandler> logger,
        TimeProvider timeProvider)
        : IRequestHandler<CancelCampaignCommand, Result>
    {
        public async Task<Result> Handle(CancelCampaignCommand request, CancellationToken cancellationToken)
        {
           
            // 1. Get Campaign (tracked).

            var campaign = await Campaigns.GetByIdAsync(request.CampaignId, cancellationToken);

            if(campaign is null)
            {
                logger.LogWarning("Campaign cancellation failed. Campaign {CampaignId} was not found.", request.CampaignId);
                return Result.Failure(CampaignErrors.NotFound);
            }

            // 2. Check campaign ownership.
            var isAllowed = await campaignAccessChecker.CanManageAsync(
                campaign,
                cancellationToken);

            if (!isAllowed)
            {
                logger.LogWarning(
                    "User is not allowed to cancel campaign {CampaignId}.",
                    request.CampaignId);

                return Result.Failure(CampaignErrors.NotFound);
            }


            // 3. Cancel the campaign.

            var now = timeProvider.GetUtcNow();
            var cancelResult = campaign.Cancel(now);

            if (cancelResult.IsError)
                return Result.Failure(cancelResult.Errors);

            //4. You must check optimistic concurrency (later when allow to use this use case from admin and campaign Manager that owner the campaign (Lost update):

            Campaigns.SetOriginalValue(campaign, c => c.RowVersion, request.RowVersion);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Campaign {CampaignId} cancelled successfully.", campaign.Id);

            return Result.Success();
        }
    }
}
