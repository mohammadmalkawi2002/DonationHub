using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.Campaigns.Commands.Create
{
    public sealed class CreateCampaignCommandValidator:AbstractValidator<CreateCampaignCommand>
    {
        public CreateCampaignCommandValidator()
        {
            RuleFor(x => x.TitleAr)
           .NotEmpty()
           .WithMessage("Arabic title is required.")
           .MaximumLength(200);

            RuleFor(x => x.TitleEn)
                .NotEmpty()
                .WithMessage("English title is required.")
                .MaximumLength(200);

            RuleFor(x => x.GoalAmount).GreaterThan(0);


            RuleFor(x => x.EndDate)
                .NotEmpty()
                .WithMessage("End date is required.");

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Category Id is required.");

           
        }
    }
}
