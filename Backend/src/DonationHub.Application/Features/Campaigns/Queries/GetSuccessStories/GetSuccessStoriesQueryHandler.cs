using DonationHub.Application.Common.Constants;
using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Common.Model;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetSuccessStories
{
    public sealed class GetSuccessStoriesQueryHandler(IAppDbContext  dbContext ,ICurrentLanguage currentLanguage)
        : IRequestHandler<GetSuccessStoriesQuery, Result<PagedList<PublicCampaignListDto>>>

    {
        public async Task<Result<PagedList<PublicCampaignListDto>>> Handle(GetSuccessStoriesQuery request, CancellationToken cancellationToken)
        {
            var isArabic = currentLanguage.Language == SupportedLanguages.Arabic;

            var query = dbContext.Campaigns.AsNoTracking();

            //filter:only Completed :
            query = query.Where(c => c.Status == CampaignStatus.Completed);

            //search:
            query = ApplySearch(query, request.SearchTerm, isArabic);

            // Count after filtering and before pagination.
            var totalCount = await query.CountAsync(cancellationToken);

            // Sorting.
            query = ApplySorting(query, request.SortColumn, request.IsDescending);

            // Pagination
            var pagedCampaigns = query
                                .Skip((request.PageNumber - 1) * request.PageSize)
                                .Take(request.PageSize);

            // Join Category for DTO projection
            var items = await (
            from campaign in pagedCampaigns
            join category in dbContext.Categories.AsNoTracking()
                on campaign.CategoryId equals category.Id
            select new PublicCampaignListDto(
                campaign.Id,
                isArabic ? campaign.TitleAr : campaign.TitleEn,
                campaign.GoalAmount.Amount,
                campaign.RaisedAmount.Amount,
                campaign.GoalAmount.Currency,
                campaign.EndDate,
                campaign.CategoryId,
                isArabic ? category.NameAr : category.NameEn,
                campaign.Status
            )
        ).ToListAsync(cancellationToken);


            var result = new PagedList<PublicCampaignListDto>(items, totalCount, request.PageNumber, request.PageSize);

            return Result<PagedList<PublicCampaignListDto>>.Success(result);
        }

        private IQueryable<Campaign> ApplySearch(IQueryable<Campaign> query, string? searchTerm, bool isArabic)
        {
            searchTerm = searchTerm?.Trim();
            if (string.IsNullOrWhiteSpace(searchTerm))
                return query;

            return isArabic
                ? query.Where(c => c.TitleAr.Contains(searchTerm))
                : query.Where(c => c.TitleEn.Contains(searchTerm));

        }

        private IQueryable<Campaign> ApplySorting(IQueryable<Campaign> query, string? sortColumn, bool isDescending)
        {
            return sortColumn?.Trim().ToLowerInvariant() switch
            {
                "enddate" => isDescending
                ? query.OrderByDescending(c => c.EndDate).ThenBy(c => c.Id)
                : query.OrderBy(c => c.EndDate).ThenBy(c => c.Id),

                "raisedamount" => isDescending
                    ? query.OrderByDescending(c => c.RaisedAmount.Amount).ThenBy(c => c.Id)
                    : query.OrderBy(c => c.RaisedAmount.Amount).ThenBy(c => c.Id),


                _ => isDescending
                        ? query.OrderByDescending(c => c.CreatedAtUtc).ThenBy(c => c.Id)
                        : query.OrderBy(c => c.CreatedAtUtc).ThenBy(c => c.Id)
            };
        }
    }
}
