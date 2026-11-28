namespace DonationHub.Api.Contracts.Campaign
{
    public sealed record UpdateCampaignRequest(
        string TitleAr,
        string TitleEn,
        string? DescriptionAr,
        string? DescriptionEn,
        decimal GoalAmount,
        DateTimeOffset EndDate,
        Guid CategoryId,
        byte[] RowVersion);
    
}
