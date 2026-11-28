using DonationHub.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.ApplicationErrors
{
    public static class CommonErrors
    {
        public static Error RateLimited =>
            Error.TooManyRequests("Common.RateLimited", "Too many requests. Try again later.");
    }
}
