using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Cancel
{
    public sealed record CancelCampaignCommand(Guid CampaignId, byte[] RowVersion) : IRequest<Result>;

}
