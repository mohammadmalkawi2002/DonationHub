using DonationHub.Application.Common.Model;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetSuccessStories
{
    public sealed record GetSuccessStoriesQuery(
        string? SearchTerm = null,
        string? SortColumn = "CreatedAt",
        bool IsDescending = true,
        int PageNumber = 1,
        int PageSize = 10) : IRequest<Result<PagedList<PublicCampaignListDto>>>;
}
