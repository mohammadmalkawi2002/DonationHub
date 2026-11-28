using DonationHub.Application.Features.Campaigns.Dtos;
using DonationHub.Domain.Common.Results;
using MediatR;


namespace DonationHub.Application.Features.Campaigns.Commands.Update
{
    public sealed record UpdateCampaignCommand(
        Guid Id,
        string TitleAr,
        string TitleEn,
        string? DescriptionAr,
        string? DescriptionEn,
        decimal GoalAmount,
        DateTimeOffset EndDate,
        Guid CategoryId,
        byte[] RowVersion) : IRequest<Result<AdminCampaignDetailsDto>>;
    
}
