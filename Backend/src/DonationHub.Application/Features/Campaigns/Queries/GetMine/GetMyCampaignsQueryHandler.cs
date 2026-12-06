using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Common.Model;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetMine
{
    public sealed class GetMyCampaignsQueryHandler (ICurrentUser currentUser,IAppDbContext dbContext)
        : IRequestHandler<GetMyCampaignsQuery, Result<PagedList<MyCampaignListDto>>>
    {
        public async Task<Result<PagedList<MyCampaignListDto>>> Handle(GetMyCampaignsQuery request, CancellationToken cancellationToken)
        {
            // 1. Get current user ID.
            var currentUserId = currentUser.UserId;

            if (!currentUser.IsAuthenticated || currentUserId is null)
            {
                return Result<PagedList<MyCampaignListDto>>.Failure(
                    Error.Unauthorized(
                        "Auth.Unauthorized",
                        "Authentication is required."));
            }

            // 2. Filter campaigns by current owner and order by creation date descending.
            var query = from campaign in dbContext.Campaigns.AsNoTracking()
                       join category in dbContext.Categories.AsNoTracking()
                          on campaign.CategoryId equals category.Id
                       where campaign.CreatedByUserId == currentUserId
                       orderby campaign.CreatedAtUtc descending, campaign.Id descending
                       select new MyCampaignListDto(
                         Id: campaign.Id,
                         TitleAr: campaign.TitleAr,
                         TitleEn: campaign.TitleEn,
                         GoalAmount: campaign.GoalAmount.Amount,
                         RaisedAmount: campaign.RaisedAmount.Amount,
                         Currency: campaign.GoalAmount.Currency,
                         EndDate: campaign.EndDate,
                         CategoryId: campaign.CategoryId,
                         CategoryNameAr: category.NameAr,
                         CategoryNameEn: category.NameEn,
                         Status: campaign.Status,
                         BannerFileName: null);

            // 3. Get total count.

            var totalCount = await query.CountAsync(cancellationToken);

            // 4. Apply pagination.
            var items = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            // 5. Build paginated response.
            var result = new PagedList<MyCampaignListDto>(
              items,
              totalCount,
              request.PageNumber,
              request.PageSize);

            return Result<PagedList<MyCampaignListDto>>.Success(result);

            
        }
    }
}
