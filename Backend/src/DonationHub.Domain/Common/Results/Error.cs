using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.Common.Results
{
    public readonly record struct Error 
    {

        private Error(string code, string description, ErrorKind type, string? propertyName = null)
        {
            Code = code;
            Description = description;
            Type = type;
            PropertyName = propertyName;
        }

        public string Code { get; }

        public string Description { get; }

        public ErrorKind Type { get; }
        public string? PropertyName { get; }


        public static Error Failure(string code = nameof(Failure), string description = "General failure.")
            => new(code, description, ErrorKind.Failure);

        public static Error Unexpected(string code = nameof(Unexpected), string description = "Unexpected error.")
            => new(code, description, ErrorKind.Unexpected);

        public static Error Validation(string code = nameof(Validation), string description = "Validation error", string? propertyName = null)
            => new(code, description, ErrorKind.Validation,propertyName);

        public static Error Conflict(string code = nameof(Conflict), string description = "Conflict error")
            => new(code, description, ErrorKind.Conflict);

        public static Error NotFound(string code = nameof(NotFound), string description = "Not found error")
            => new(code, description, ErrorKind.NotFound);

        public static Error Unauthorized(string code = nameof(Unauthorized), string description = "Unauthorized error")
            => new(code, description, ErrorKind.Unauthorized);

        public static Error Forbidden(string code = nameof(Forbidden), string description = "Forbidden error")
            => new(code, description, ErrorKind.Forbidden);

        public static Error UnprocessableEntity(string code, string description)
       => new(code, description, ErrorKind.UnprocessableEntity);

        public static Error PayloadTooLarge(string code, string description)
      => new(code, description, ErrorKind.PayloadTooLarge);

        public static Error TooManyRequests(string code,
                                            string description)
            => new(code, description, ErrorKind.TooManyRequests);


        public static Error Create(int type, string code, string description)
            => new(code, description, (ErrorKind)type);


    }

}
