using DonationHub.Application.Common.Model;
using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Queries.GetList
{
    public sealed record GetCampaignsQuery(
        string? SearchTerm=null,
        CampaignStatus? Status=null,
        Guid? CategoryId=null,
        string? SortColumn= "CreatedAt",
        bool IsDescending = true,
        int PageNumber = 1,
        int PageSize = 10) 
        : IRequest<Result<PagedList<PublicCampaignListDto>>>;
    
}
