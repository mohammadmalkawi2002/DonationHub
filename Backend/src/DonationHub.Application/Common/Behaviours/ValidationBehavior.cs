using DonationHub.Domain.Common.Results;
using DonationHub.Domain.Common.Results.Abstractions;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Behaviours
{
    public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse>
            where TRequest : IRequest<TResponse>
            where TResponse : IResult
    {

        private readonly IEnumerable<IValidator<TRequest>> _validators = validators;


        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken ct)
        {
            //1 if you do not have any validator ==> stop do not complete
            if (!_validators.Any())
            {
                return await next(ct);
            }


            //here: means you have validator => encapsulate the req inside a context that fluent validation understand it :

            var context = new ValidationContext<TRequest>(request);

            // Execute all validators sequentially and collect their failures.
            var validationFailures = new List<ValidationFailure>();


            foreach (var validator in _validators)
            {
                var result = await validator.ValidateAsync(context, ct);
                validationFailures.AddRange(result.Errors);
            }


            //3. get all the errors from all the validators and convert them to a list of Error (custom):
          
            var errors = validationFailures.Select(error => Error.Validation(
                code: "Validation.Failed",
                description: error.ErrorMessage,
                propertyName: error.PropertyName))
                .ToList();

            if (errors.Count == 0)
            {
                return await next(ct);
            }

            
            return (dynamic)errors;

        }
    }
}
