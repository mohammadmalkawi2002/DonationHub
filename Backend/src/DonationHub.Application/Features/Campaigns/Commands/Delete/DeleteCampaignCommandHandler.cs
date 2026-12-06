using DonationHub.Application.Common.Interfaces;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Delete
{
    public sealed class DeleteCampaignCommandHandler (
        IGenericRepository<Campaign> campaigns,
        IUnitOfWork unitOfWork,
        ILogger<DeleteCampaignCommandHandler> logger,
        ICampaignAccessChecker campaignAccessChecker)
        : IRequestHandler<DeleteCampaignCommand, Result>
    {
        public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
        {
            //1. Get campaign:
            var campaign = await campaigns.GetByIdAsync(request.Id, cancellationToken);
           
            if(campaign is null) 
            {
                logger.LogWarning("Campaign Deletion failed. Campaign {CampaignId} was not found.", request.Id);
                return Result.Failure(CampaignErrors.NotFound);
            }

            //2. Check if user is allowed to delete campaign
            var isAllowed = await campaignAccessChecker.CanManageAsync(
                campaign,
                cancellationToken);

            if (!isAllowed)
            {
                logger.LogWarning(
                    "User is not allowed to delete campaign {CampaignId}.",
                    request.Id);

                return Result.Failure(CampaignErrors.NotFound);
            }


            //3. Call Remove(entity) for soft delete
            campaigns.Remove(campaign);
            //4. Save changes
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Campaign {CampaignId} Deleted Sucessfully", campaign.Id);

            return Result.Success();

        }
    }
}
