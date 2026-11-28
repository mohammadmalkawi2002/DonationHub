using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Dtos
{
    public sealed record PublicCampaignListDto(
     Guid Id,
     string Title,
     decimal GoalAmount,
     decimal RaisedAmount,
     string Currency,
     DateTimeOffset EndDate,
     Guid CategoryId,
     string CategoryName,
     CampaignStatus Status
 );
}
