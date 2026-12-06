using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Authorization.Requirements
{
    public class CampaignOwnershipRequirement:IAuthorizationRequirement
    {
    }
}
