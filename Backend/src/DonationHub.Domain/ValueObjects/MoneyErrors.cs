using DonationHub.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.ValueObjects
{
    public static class MoneyErrors
    {
        public static readonly Error AmountCannotBeNegative =
            Error.Validation(
                "Money.AmountCannotBeNegative",
                "Money amount must be greater than or equal zero.");

        public static readonly Error InvalidCurrency =
            Error.Validation(
                "Money.InvalidCurrency",
                "Invalid currency code.");
    }
}
