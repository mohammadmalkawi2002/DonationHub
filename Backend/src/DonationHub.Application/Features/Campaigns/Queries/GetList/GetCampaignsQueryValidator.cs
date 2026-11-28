using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Queries.GetList
{
    public sealed class GetCampaignsQueryValidator:AbstractValidator<GetCampaignsQuery>
    {

        private static readonly HashSet<string> AllowedSortColumns =
             new(StringComparer.OrdinalIgnoreCase)
    {
        "CreatedAt",
        "EndDate",
        "RaisedAmount"
    };
        public GetCampaignsQueryValidator()
        {
            RuleFor(x=>x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue)
                .WithMessage("The provided campaign status is invalid");

            RuleFor(x => x.SearchTerm)
                .MaximumLength(200)
                .When(x => !string.IsNullOrWhiteSpace(x.SearchTerm))
                .WithMessage("Search term must not exceed 200 characters.");


            RuleFor(x => x.SortColumn)
            .Must(BeValidSortColumn)
            .WithMessage(
                "SortColumn must be CreatedAt, EndDate, or RaisedAmount.");

        }

        private static bool BeValidSortColumn(string? sortColumn)
        {
            if (string.IsNullOrWhiteSpace(sortColumn))
                return true;

            return AllowedSortColumns.Contains(sortColumn.Trim());
        }
    }
}
