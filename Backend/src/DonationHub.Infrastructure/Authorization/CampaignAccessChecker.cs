using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.SecurityManager.Authorization;
using DonationHub.Domain.Entities.Campaigns;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Authorization
{
    public sealed class CampaignAccessChecker(IAuthorizationService authorizationService,IHttpContextAccessor httpContextAccessor) : ICampaignAccessChecker
    {
        public async Task<bool> CanManageAsync(Campaign campaign, CancellationToken cancellationToken)
        {

            var user = httpContextAccessor.HttpContext?.User;

            if (user is null)
                return false;

            var result = await authorizationService.AuthorizeAsync(
                user,
                campaign,
                Policies.CampaignOwner);

            return result.Succeeded;
        }
    }
}
