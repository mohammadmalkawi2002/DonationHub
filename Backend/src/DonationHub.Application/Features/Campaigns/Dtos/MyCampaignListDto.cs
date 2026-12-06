using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Dtos
{
    public sealed record MyCampaignListDto(
        Guid Id,
        string TitleAr,
        string TitleEn,
        decimal GoalAmount,
        decimal RaisedAmount,
        string Currency,
        DateTimeOffset EndDate,
        Guid CategoryId,
        string CategoryNameAr,
        string CategoryNameEn,
        CampaignStatus Status,
        string? BannerFileName
        );
    
    
}
