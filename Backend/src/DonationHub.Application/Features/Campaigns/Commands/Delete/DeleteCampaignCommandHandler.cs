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
    public sealed class DeleteCampaignCommandHandler (IGenericRepository<Campaign> campaigns,IUnitOfWork unitOfWork,ILogger<DeleteCampaignCommandHandler> logger)
        : IRequestHandler<DeleteCampaignCommand, Result>
    {
        public async Task<Result> Handle(DeleteCampaignCommand request, CancellationToken cancellationToken)
        {
            //Get campaign:
            var campaign = await campaigns.GetByIdAsync(request.Id, cancellationToken);
            //campaign Fpund?
            if(campaign is null) 
            {
                logger.LogWarning("Campaign Deletion failed. Campaign {CampaignId} was not found.", request.Id);
                return Result.Failure(CampaignErrors.NotFound);
            }

            //call Remove(entity) Soft delete 
            campaigns.Remove(campaign);
            //save
            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Campaign {CampaignId} Deleted Sucessfully", campaign.Id);

            return Result.Success();

        }
    }
}
