using DonationHub.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.ApplicationErrors
{
    public static class PaymentErrors
    {
        public static Error InvalidSignature =>
            Error.Validation(
                "Payment.InvalidSignature",
                "Stripe webhook signature invalid");
    }
}
