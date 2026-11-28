using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Delete
{
    public sealed record DeleteCampaignCommand(Guid Id) : IRequest<Result>;
   
}
