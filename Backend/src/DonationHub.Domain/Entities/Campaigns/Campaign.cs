using DonationHub.Domain.Common;
using DonationHub.Domain.Common.Interfaces;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;


namespace DonationHub.Domain.Entities.Campaigns
{
    public sealed class Campaign : Entity, ISoftDeletable
    {
        // Used by EF Core.
        private Campaign()
        {


        }
        private Campaign(
            string titleAr,
            string titleEn,
            string? descriptionAr,
            string? descriptionEn,
            Money goalAmount,
            Money raisedAmount,
            DateTimeOffset endDate,
            Guid categoryId,
            string? bannerFileName,
            Guid createdByUserId,
            DateTimeOffset createdAtUtc)
        {
            TitleAr = titleAr;
            TitleEn = titleEn;
            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;

            GoalAmount = goalAmount;
            RaisedAmount = raisedAmount;

            EndDate = endDate;
            CreatedAtUtc = createdAtUtc;
            CategoryId = categoryId;
            BannerFileName = bannerFileName;

            CreatedByUserId = createdByUserId;
            Status = CampaignStatus.Active;
        }


        public string TitleAr { get; private set; } = string.Empty;
        public string TitleEn { get; private set; } = string.Empty;
        public string? DescriptionAr { get; private set; }
        public string? DescriptionEn { get; private set; }
        public Money GoalAmount { get; private set; } = null!;
        public Money RaisedAmount { get; private set; } = null!;
        public DateTimeOffset EndDate { get; private set; }
        public DateTimeOffset CreatedAtUtc { get; private set; }
        public DateTimeOffset? UpdatedAtUtc { get; private set; }
        public Guid CategoryId { get; private set; }
        public string? BannerFileName { get; private set; }
        public CampaignStatus Status { get; private set; }
        public Guid CreatedByUserId { get; private set; }
        public bool IsDeleted { get; private set; }
        public DateTimeOffset? DeletedAtUtc { get; private set; }
        public byte[] RowVersion { get; private set; } = [];


        public static Result<Campaign> Create(
            string titleAr,
            string titleEn,
            string? descriptionAr,
            string? descriptionEn,
            decimal goalAmount,
            string currency,
            DateTimeOffset endDate,
            Guid categoryId,
            Guid createdByUserId,
            DateTimeOffset nowUtc,
            string? bannerFileName = null)
        {
            if (string.IsNullOrWhiteSpace(titleAr))
                return Result<Campaign>.Failure(CampaignErrors.TitleArRequired);

            if (string.IsNullOrWhiteSpace(titleEn))
                return Result<Campaign>.Failure(CampaignErrors.TitleEnRequired);

            if (categoryId == Guid.Empty)
                return Result<Campaign>.Failure(CampaignErrors.CategoryIdRequired);

            // Rule 1: GoalAmount must be greater than zero.
            if (goalAmount <= 0)
            {
                return Result<Campaign>.Failure(
                    CampaignErrors.GoalAmountMustBePositive);
            }


            // Rule 2: EndDate must be in the future.
            if (endDate <= nowUtc)
            {
                return Result<Campaign>.Failure(
                    CampaignErrors.EndDateInPast);
            }

            var moneyResult = Money.Create(goalAmount, currency);
            if (!moneyResult.IsSuccess)
                return Result<Campaign>.Failure(moneyResult.Errors);

            var goalMoney = moneyResult.Value;
            // A new campaign starts with zero raised amount.
            var raisedAmountResult = Money.Zero(goalMoney.Currency);

            var campaign = new Campaign(
                titleAr.Trim(),
                titleEn.Trim(),
                descriptionAr?.Trim(),
                descriptionEn?.Trim(),
                goalMoney,
                raisedAmountResult.Value,
                endDate,
                categoryId,
                bannerFileName?.Trim(),
                createdByUserId,
                nowUtc);

            return Result<Campaign>.Success(campaign);
        }


        public Result Update(
            string titleAr,
            string titleEn,
            string? descriptionAr,
            string? descriptionEn,
            decimal newGoalAmount,
            string currency,
            DateTimeOffset newEndDate,
            Guid categoryId,
            DateTimeOffset nowUtc) 
        {
            // 1. Ensure the campaign is active and has not already expired by date
            // (to ensure later when add background job if background job has not run yet, so the campaign's status is still Active)

            if (Status != CampaignStatus.Active || EndDate<=nowUtc)
            {
                return Result.Failure(CampaignErrors.NotActive);

            }

            // 2. Validate GoalAmount.

            var goalAmountResult = ValidateGoalAmount(newGoalAmount, currency);

            if (goalAmountResult.IsError)
            {
                return Result.Failure(goalAmountResult.Errors);
            }

            // 3. Validate EndDate.
            var endDateResult = ValidateEndDate(newEndDate, nowUtc);

            if (endDateResult.IsError)
                return Result.Failure(endDateResult.Errors);

            // 4. Validate other required fields.
            if (string.IsNullOrWhiteSpace(titleAr))
                return Result.Failure(CampaignErrors.TitleArRequired);

            if (string.IsNullOrWhiteSpace(titleEn))
                return Result.Failure(CampaignErrors.TitleEnRequired);

            if (categoryId == Guid.Empty)
                return Result.Failure(CampaignErrors.CategoryIdRequired);

            // 5. Apply all changes.
            TitleAr = titleAr.Trim();
            TitleEn = titleEn.Trim();
            DescriptionAr = descriptionAr?.Trim();
            DescriptionEn = descriptionEn?.Trim();
            CategoryId = categoryId;
            GoalAmount = goalAmountResult.Value;
            EndDate = newEndDate;
            UpdatedAtUtc = nowUtc;

            return Result.Success();
        }

      private Result ValidateEndDate(DateTimeOffset newEndDate, DateTimeOffset nowUtc)
        {
            if (newEndDate <= nowUtc)
                return Result.Failure(CampaignErrors.EndDateInPast);

            return Result.Success();
        }



     private Result<Money> ValidateGoalAmount(decimal newGoalAmount,string currency) 
        {
            // Campaign business rule: goal amount must be positive.
            if (newGoalAmount <= 0)
            {
                return Result<Money>.Failure(
                    CampaignErrors.GoalAmountMustBePositive);
            }

            // Create Money after validating the campaign-specific rule.

            var moneyResult = Money.Create(newGoalAmount, currency);

            if (moneyResult.IsError)
            {
                return Result<Money>.Failure(moneyResult.Errors);
            }

            // Campaign business rule: goal cannot be below raised amount.
            var comparisonResult = moneyResult.Value.IsGreaterThanOrEqualTo(RaisedAmount);

            if (comparisonResult.IsError)
            {
                return Result<Money>.Failure(comparisonResult.Errors);
            }


            if (!comparisonResult.Value)
            {
                return Result<Money>.Failure(
                    CampaignErrors.GoalBelowRaised);
            }

            return Result<Money>.Success(moneyResult.Value);
    
        }

       


        /// <summary>
        ///  Checks whether the campaign can accept a new donation.
        /// </summary>
        /// <param name="nowUtc"></param>
        /// <returns></returns>
        public Result CanAcceptDonation(DateTimeOffset nowUtc)
        {
            // Rule 3: Campaign must be Active.
            if (Status != CampaignStatus.Active)
            {
                return Result.Failure(
                    CampaignErrors.NotActive);
            }

            // Rule 3: Campaign end date must not have passed.
            if (EndDate <= nowUtc)
            {
                return Result.Failure(
                    CampaignErrors.NotActive);
            }

            return Result.Success();
        }

        public Result RecordSuccessfulDonation(Money donationAmount, DateTimeOffset updatedAtUtc)
        {
            ArgumentNullException.ThrowIfNull(donationAmount);
            // Rule 5: Add only the amount of a successful donation:
            var additionResult = RaisedAmount.Add(donationAmount);

            if (additionResult.IsError)
            {
                return Result.Failure(additionResult.Errors);
            }

            var newRaisedAmount = additionResult.Value;
            // Rule 6: Check whether the campaign has reached its goal.
            var comparisonResult =
                newRaisedAmount.IsGreaterThanOrEqualTo(GoalAmount);

            if (comparisonResult.IsError)
            {
                return Result.Failure(comparisonResult.Errors);
            }

            RaisedAmount = newRaisedAmount;
            UpdatedAtUtc = updatedAtUtc;

            // If the raised amount has reached or exceeded the goal, mark the campaign as Completed.
            // Complete only if the campaign is still Active.
            
            if (Status == CampaignStatus.Active && comparisonResult.Value)
            {
                MarkAsCompleted();
            }

            return Result.Success();
        }


        // Expires the campaign only when its end date has passed.
        public Result<bool> TryMarkExpired(DateTimeOffset nowUtc)
        {
            // Final states cannot transition to another state.
            if (Status != CampaignStatus.Active)
            {
                return Result<bool>.Success(false);
            }

            if (EndDate > nowUtc)
            {
                return Result<bool>.Success(false);
            }

            Status = CampaignStatus.Expired;
            UpdatedAtUtc = nowUtc;

            return Result<bool>.Success(true);
        }

        /// <summary>
        /// Changes the campaign to Completed when its goal is reached.
        /// </summary>
        private void MarkAsCompleted()
        {
            Status = CampaignStatus.Completed;
        }

        /// <summary>
        /// Cancels the campaign if it is currently active.
        /// </summary>
        public Result Cancel(DateTimeOffset nowUtc)
        {
            
            if (Status == CampaignStatus.Cancelled)
            {
                return Result.Failure(CampaignErrors.AlreadyCancelled);
            }


            if (Status!=CampaignStatus.Active)
            {
                return Result.Failure(CampaignErrors.NotActive);
            }

            Status = CampaignStatus.Cancelled;
            UpdatedAtUtc = nowUtc;

            return Result.Success();
        }

        // Explicit Interface Implementation
        void ISoftDeletable.Delete(DateTimeOffset deletedAtUtc)
        {
            IsDeleted = true;
            DeletedAtUtc = deletedAtUtc;
        }

        void ISoftDeletable.Restore()
        {
            IsDeleted = false;
            DeletedAtUtc = null;
        }
    }
}
