namespace DonationHub.Api.Contracts.Campaign
{
    public sealed record CreateCampaignRequest(
        string TitleAr,
        string TitleEn,
        string? DescriptionAr,
        string? DescriptionEn,
        decimal GoalAmount,
        DateTimeOffset EndDate,
        Guid CategoryId,
        string? BannerFileName);
    
}
