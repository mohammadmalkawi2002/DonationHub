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
    public sealed class CancelCampaignCommandHandler (IGenericRepository<Campaign> Campaigns,IUnitOfWork unitOfWork,ILogger<CancelCampaignCommandHandler> logger,TimeProvider timeProvider)
        : IRequestHandler<CancelCampaignCommand, Result>
    {
        public async Task<Result> Handle(CancelCampaignCommand request, CancellationToken cancellationToken)
        {
            // TODO: Sprint 3(cancel) - Extend authorization to Campaign Manager.
            // Campaign Managers must only be allowed to cancel campaigns
            // they created (Campaign.CreatedByUserId == currentUser.UserId)==> check (OwnerShip)..
            // Admin can continue managing all campaigns.


            //2. Get the Campaign (tracked)

            var campaign = await Campaigns.GetByIdAsync(request.CampaignId, cancellationToken);

            if(campaign is null)
            {
                logger.LogWarning("Campaign cancellation failed. Campaign {CampaignId} was not found.", request.CampaignId);
                return Result.Failure(CampaignErrors.NotFound);
            }

            
            // 3. Cancel the campaign.

            var now = timeProvider.GetUtcNow();
            var cancelResult = campaign.Cancel(now);

            if (cancelResult.IsError)
                return Result.Failure(cancelResult.Errors);

            //You must check optimitic concurrency(later when allow to use this use case from admin and campagin Manager that owner the campagin (Lost update):

            Campaigns.SetOriginalValue(campaign, c => c.RowVersion, request.RowVersion);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Campaign {CampaignId} cancelled successfully.", campaign.Id);

            return Result.Success();
        }
    }
}
