using DonationHub.Domain.Entities.Campaigns;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Common.Interfaces
{
    /// <summary>
    /// Provides an abstraction for campaign access authorization,
    /// keeping the Application layer independent of ASP.NET Core Authorization.
    /// The Infrastructure layer implements this abstraction using IAuthorizationService.
    /// </summary>
    public interface ICampaignAccessChecker
    {
        Task<bool> CanManageAsync(
      Campaign campaign,
      CancellationToken cancellationToken);
    }
}
