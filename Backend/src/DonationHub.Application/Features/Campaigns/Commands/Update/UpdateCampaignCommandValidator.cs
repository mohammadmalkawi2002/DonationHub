using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Update
{
    public sealed class UpdateCampaignCommandValidator:AbstractValidator<UpdateCampaignCommand>
    {
        public UpdateCampaignCommandValidator()
        {
                 RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Campaign Id is required .");

                  RuleFor(x => x.TitleAr)
                 .NotEmpty()
                 .WithMessage("Arabic title is required.")
                 .MaximumLength(200);

                 RuleFor(x => x.TitleEn)
                .NotEmpty()
                .WithMessage("English title is required.")
                .MaximumLength(200);

            //TODO: Note if we add goal >0 ==> the domain error GoalMustbepositve never appear check with instructor:
            RuleFor(x => x.GoalAmount)
           .GreaterThan(0);

                 RuleFor(x => x.EndDate)
                .NotEmpty()
                .WithMessage("End date is required.");

                 RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category Id is required.");

            RuleFor(x => x.RowVersion)
                .NotEmpty()
                .Must(v => v is { Length: 8 })
                .WithMessage("RowVersion must be the 8-byte value returned by the API.");
        }
    }
}
