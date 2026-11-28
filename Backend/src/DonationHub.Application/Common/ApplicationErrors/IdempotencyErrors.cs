using DonationHub.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.ApplicationErrors
{
    public static class IdempotencyErrors
    {
        public static Error KeyReusedWithDifferentRequest =>
            Error.UnprocessableEntity(
                "Idempotency.KeyReusedWithDifferentRequest",
                "Same Idempotency-Key with a different body");
    }
}
