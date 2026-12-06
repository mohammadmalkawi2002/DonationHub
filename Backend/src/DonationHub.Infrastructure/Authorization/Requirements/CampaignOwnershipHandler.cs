using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.SecurityManager.Authorization;
using DonationHub.Domain.Entities.Campaigns;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace DonationHub.Infrastructure.Authorization.Requirements
{
    public class CampaignOwnershipHandler : AuthorizationHandler<CampaignOwnershipRequirement, Campaign>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            CampaignOwnershipRequirement requirement,
            Campaign resource)
        {

            //1. Admin can access any Campaign ==> allow:
            if (context.User.IsInRole(RoleNames.Admin))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            //2. Campaign Manager can manage only their own campaigns.

            var userIdClaim = context.User.FindFirstValue(
                ApplicationClaimTypes.Subject);

            if (context.User.IsInRole(RoleNames.CampaignManager) &&
                Guid.TryParse(userIdClaim, out var userId) &&
                resource.CreatedByUserId == userId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;

            
        }
    }
}
