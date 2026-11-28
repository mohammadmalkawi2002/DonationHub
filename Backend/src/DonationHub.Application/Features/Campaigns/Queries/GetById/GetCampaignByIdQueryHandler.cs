using DonationHub.Application.Common.Constants;
using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetById
{
    public sealed class GetCampaignByIdQueryHandler(
        IAppDbContext dbContext,
        TimeProvider timeProvider,
        ICurrentLanguage currentLanguage) : IRequestHandler<GetCampaignByIdQuery, Result<PublicCampaignDetailsDto>>
    {
        public async Task<Result<PublicCampaignDetailsDto>> Handle(GetCampaignByIdQuery request, CancellationToken cancellationToken)
        {
           
            var isArabic = currentLanguage.Language == SupportedLanguages.Arabic;


            var campaignData = await (
                                         from campaign in dbContext.Campaigns.AsNoTracking()
                                         join category in dbContext.Categories.AsNoTracking()
                                             on campaign.CategoryId equals category.Id
                                         where campaign.Id == request.Id
                                         select new
                                         {
                                             campaign.Id,

                                             Title = isArabic ? campaign.TitleAr : campaign.TitleEn,
                                             Description = isArabic
                                                 ? campaign.DescriptionAr
                                                 : campaign.DescriptionEn,

                                             GoalAmount = campaign.GoalAmount.Amount,
                                             RaisedAmount = campaign.RaisedAmount.Amount,
                                             Currency = campaign.GoalAmount.Currency,

                                             campaign.EndDate,
                                             campaign.CreatedAtUtc,
                                             campaign.UpdatedAtUtc,

                                             campaign.CategoryId,
                                             CategoryName = isArabic ? category.NameAr : category.NameEn,

                                             campaign.BannerFileName,
                                             campaign.Status,
                                             campaign.RowVersion
                                         })
                                         .FirstOrDefaultAsync(cancellationToken);


            if (campaignData is null)
                return Result<PublicCampaignDetailsDto>.Failure(CampaignErrors.NotFound);

            var nowUtc = timeProvider.GetUtcNow();

            var progressPercent = CampaignCalculations.ProgressPercent(
                campaignData.RaisedAmount,
                campaignData.GoalAmount);

            var daysLeft = CampaignCalculations.DaysLeft(
                campaignData.EndDate,
                nowUtc);

            var response = new PublicCampaignDetailsDto(
                campaignData.Id,
                campaignData.Title,
                campaignData.Description,
                campaignData.GoalAmount,
                campaignData.RaisedAmount,
                campaignData.Currency,
                campaignData.EndDate,
                campaignData.CreatedAtUtc,
                campaignData.UpdatedAtUtc,
                campaignData.CategoryId,
                campaignData.CategoryName,
                campaignData.BannerFileName,
                campaignData.Status,
                progressPercent,
                daysLeft,
                campaignData.RowVersion);



            return Result<PublicCampaignDetailsDto>.Success(response);
        }
    }
}
