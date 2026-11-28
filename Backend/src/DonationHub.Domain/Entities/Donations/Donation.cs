using DonationHub.Domain.Common;
using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Entities.Campaigns;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Entities.Donations
{
    public sealed class Donation : Entity
    {

        private Donation()
        {

        }
        private Donation(Guid campaignId, Guid donorUserId, Money amount, DateTimeOffset createdAtUtc)
        {
            CampaignId = campaignId;
            DonorUserId = donorUserId;
            Amount = amount;
            Status = DonationStatus.Pending;
            CreatedAtUtc = createdAtUtc;

        }

        public Guid CampaignId { get; private set; }

        public Guid DonorUserId { get; private set; }

        public Money Amount { get; private set; } = null!;

        public DonationStatus Status { get; private set; }

        public DateTimeOffset? CompletedAt { get; private set; }

        public string? FailureReason { get; private set; }

        public string? ReceiptNumber { get; private set; }

        public string? ReceiptFileName { get; private set; }

        public DateTimeOffset CreatedAtUtc { get; private set; }


        public static Result<Donation> Create(
            Campaign campaign,
            Guid donorUserId,
            Money amount,
            decimal minimumAmount,
            decimal maximumAmount,
            DateTimeOffset createdAtUtc) 
        {
            ArgumentNullException.ThrowIfNull(campaign);
            ArgumentNullException.ThrowIfNull(amount);
            // Ensure the campaign can accept donations.
            var campaignResult = campaign.CanAcceptDonation(createdAtUtc);

            if (campaignResult.IsError)
                return Result<Donation>.Failure(campaignResult.Errors);

            if (donorUserId == Guid.Empty)
                return Result<Donation>.Failure(DonationErrors.DonorUserIdRequired);

            if (minimumAmount <= 0 || maximumAmount < minimumAmount)
                return Result<Donation>.Failure(DonationErrors.InvalidAmountLimits);

            if (amount.Amount < minimumAmount || amount.Amount > maximumAmount)
                return Result<Donation>.Failure(DonationErrors.AmountOutOfRange);

            var donation = new Donation(campaign.Id, donorUserId, amount, createdAtUtc);

            return Result<Donation>.Success(donation);
        }



       
        public Result MarkAsSucceeded(
            Campaign campaign,
            DateTimeOffset completedAtUtc,
            string? receiptNumber = null,
            string? receiptFileName = null)
        {
            if (Status != DonationStatus.Pending)
                return Result.Failure(DonationErrors.InvalidState);

            ArgumentNullException.ThrowIfNull(campaign);
            // 2. Ensure the campaign matches the donation's associated campaign.
            if (campaign.Id != CampaignId)
                return Result.Failure(DonationErrors.CampaignMismatch);

            // 3. Update the campaign's raised amount.
            var campaignResult = campaign.RecordSuccessfulDonation(Amount, completedAtUtc);


            if (campaignResult.IsError)
                return Result.Failure(campaignResult.Errors);

            // 4. Mark the donation as succeeded.
            Status = DonationStatus.Succeeded;
            CompletedAt = completedAtUtc;
            ReceiptNumber = receiptNumber;
            ReceiptFileName = receiptFileName;

            return Result.Success();
        }

        public Result MarkAsFailed(string? failureReason, DateTimeOffset completedAtUtc)
        {
            if (Status != DonationStatus.Pending)
                return Result.Failure(DonationErrors.InvalidState);

            Status = DonationStatus.Failed;
            FailureReason = failureReason;
            CompletedAt = completedAtUtc;

            return Result.Success();
        }
    }
    }
