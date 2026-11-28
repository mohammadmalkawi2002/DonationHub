using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetById
{
    public sealed record GetCampaignByIdQuery(Guid Id) : IRequest<Result<PublicCampaignDetailsDto>>;
    
}
