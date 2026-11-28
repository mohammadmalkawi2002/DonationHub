using DonationHub.Domain.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.ApplicationErrors
{
    public static class FileErrors
    {
        public static Error InvalidType =>
            Error.Validation(
                "File.InvalidType",
                "File type is not allowed.");

        public static Error TooLarge =>
            Error.PayloadTooLarge(
                "File.TooLarge",
                "File exceeds the maximum size");
    }
}
