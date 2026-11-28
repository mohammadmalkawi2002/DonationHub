using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Entities.Campaigns
{
    public static class CampaignCalculations
    {
        public static decimal ProgressPercent(decimal raisedAmount, decimal goalAmount)
        {
            if (goalAmount <= 0)
                return 0;

            var percentage = raisedAmount / goalAmount * 100m;

            return Math.Min(100m, Math.Round(percentage, 2));
        }

        public static int DaysLeft(DateTimeOffset endDate, DateTimeOffset nowUtc)
        {
            var remaining = endDate - nowUtc;

            return remaining <= TimeSpan.Zero
                ? 0
                : (int)Math.Ceiling(remaining.TotalDays);
        }
    }
}
