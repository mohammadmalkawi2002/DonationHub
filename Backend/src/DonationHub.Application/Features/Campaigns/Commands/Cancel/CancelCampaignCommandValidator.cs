using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Cancel
{
    public sealed class CancelCampaignCommandValidator:AbstractValidator<CancelCampaignCommand>
    {
        public CancelCampaignCommandValidator()
        {
            RuleFor(c => c.CampaignId)
                .NotEmpty()
                .WithMessage("Campaign Id is required");

            RuleFor(c => c.RowVersion)
               .NotEmpty()
               .WithMessage("RowVersion  is required");
        }
    }
}
