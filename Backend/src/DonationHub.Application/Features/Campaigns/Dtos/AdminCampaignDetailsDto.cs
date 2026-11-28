using DonationHub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Dtos
{
    /// <summary>
    /// Used for Responses :
    /// POST /campaigns
    /// PUT /campaigns/{id
    /// </summary>

    public sealed record AdminCampaignDetailsDto(
    Guid Id,
    string TitleAr,
    string TitleEn,
    string? DescriptionAr,
    string? DescriptionEn,
    decimal GoalAmount,
    decimal RaisedAmount,
    string Currency,
    DateTimeOffset EndDate,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    Guid CategoryId,
    string CategoryNameAr,
    string CategoryNameEn,
    string? BannerFileName,
    CampaignStatus Status,
    Guid CreatedByUserId,
    byte[] RowVersion
);



}
