using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Dtos
{
    /// <summary>
    /// used for GET /campaigns/{id} one lang
    /// </summary>

    public sealed record PublicCampaignDetailsDto(
        Guid Id,
        string Title,
        string? Description,
        decimal GoalAmount,
        decimal RaisedAmount,
        string Currency,
        DateTimeOffset EndDate,
        DateTimeOffset CreatedAtUtc,
        DateTimeOffset? UpdatedAtUtc,
        Guid CategoryId,
        string CategoryName,
        string? BannerFileName,
        CampaignStatus Status,
        decimal ProgressPercent,
        int DaysLeft,
        byte[] RowVersion
    );


   
}
