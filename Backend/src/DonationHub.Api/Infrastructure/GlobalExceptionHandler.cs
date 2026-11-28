using DonationHub.Domain.Entities.Campaigns;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Diagnostics;

namespace DonationHub.Api.Infrastructure;

public class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {

        // Handle optimistic concurrency conflicts and Map it  HTTP 409 Conflict..:
        if (exception is DbUpdateConcurrencyException concurrencyException) 
        {
            // Identify the conflicting entity and map it to the appropriate error.
            var isCampaignConflict = concurrencyException.Entries
                .Any(entry => entry.Entity is Campaign);

            var code = isCampaignConflict
                    ? CampaignErrors.ConcurrencyConflict.Code
                    : "Resource.ConcurrencyConflict";

            var description = isCampaignConflict
                             ? CampaignErrors.ConcurrencyConflict.Description
                             : "The resource was modified by another request.";
            logger.LogWarning(
                exception,
                "Concurrency conflict detected. Code: {Code}. TraceId: {TraceId}",
                code,
                Activity.Current?.Id ?? httpContext.TraceIdentifier);

            httpContext.Response.StatusCode = StatusCodes.Status409Conflict;

            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title =description
            };

            problemDetails.Extensions["code"] = code;

            return await problemDetailsService.TryWriteAsync(
                new ProblemDetailsContext
                {
                    HttpContext = httpContext,
                    ProblemDetails = problemDetails
                });
        }


        // Handle all other unexpected exceptions.
        logger.LogError(
            exception,
            "Unhandled exception. TraceId: {TraceId}",
            Activity.Current?.Id ?? httpContext.TraceIdentifier);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = { Status = 500 }
            });



    }
}
