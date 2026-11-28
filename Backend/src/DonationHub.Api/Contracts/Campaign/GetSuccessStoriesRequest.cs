using DonationHub.Domain.Enums;

namespace DonationHub.Api.Contracts.Campaign
{
    public class GetSuccessStoriesRequest
    {
        public string? SearchTerm { get; init; }
        public string? SortColumn { get; init; } = "CreatedAt";

        public bool IsDescending { get; init; } = true;

        public int PageNumber { get; init; } = 1;

        public int PageSize { get; init; } = 10;
    }
}
