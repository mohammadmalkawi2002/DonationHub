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
            var raisedAmount = Money.Zero(goalMoney);

            var campaign = new Campaign(
                titleAr.Trim(),
                titleEn.Trim(),
                descriptionAr?.Trim(),
                descriptionEn?.Trim(),
                goalMoney,
                raisedAmount,
                endDate,
                categoryId,
                bannerFileName?.Trim(),
                createdByUserId,
                nowUtc);

            return Result<Campaign>.Success(campaign);
        }

        /// <summary>
        ///Changes the campaign end date after validating the new date.
        /// </summary>
        /// <param name="newEndDate"></param>
        /// <param name="nowUtc"></param>
        /// <returns></returns>
        public Result ChangeEndDate(DateTimeOffset newEndDate, DateTimeOffset nowUtc)
        {
            if (Status != CampaignStatus.Active)
            {
                return Result.Failure(CampaignErrors.NotActive);
            }
            if (newEndDate <= nowUtc)
            {
                return Result.Failure(
                    CampaignErrors.EndDateInPast);
            }

            EndDate = newEndDate;
            UpdatedAtUtc = nowUtc;
            return Result.Success();
        }

        /// <summary>
        /// Changes the campaign goal without allowing it below RaisedAmount.
        /// </summary>
        /// <param name="newGoalAmount"></param>
        /// <returns></returns>
        public Result ChangeGoalAmount(Money newGoalAmount, DateTimeOffset updatedAtUtc)
        {

            if (Status != CampaignStatus.Active)
            {
                return Result.Failure(CampaignErrors.NotActive);
            }

            ArgumentNullException.ThrowIfNull(newGoalAmount);

            if (newGoalAmount.Amount <= 0)
            {
                return Result.Failure(
                    CampaignErrors.GoalAmountMustBePositive);
            }

            var comparisonResult = newGoalAmount.IsGreaterThanOrEqualTo(RaisedAmount);

            if (comparisonResult.IsError)
            {
                return Result.Failure(comparisonResult.Errors);

            }

            // Rule 7: GoalAmount cannot be lower than RaisedAmount.(here mean newGoalAmount<=RaisedAmount())
            if (!comparisonResult.Value)
            {
                return Result.Failure(
                    CampaignErrors.GoalBelowRaised);
            }

            GoalAmount = newGoalAmount;
            UpdatedAtUtc = updatedAtUtc;
            return Result.Success();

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
            //   هون بنقترض انه هاذ الفنكشن  المستدعي اله تاكد مسبقا من انتقال التبرع الىSucced
            //وانه لم يسحل مرتين  لازم تكون مضمونة  هاي المسؤولية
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
