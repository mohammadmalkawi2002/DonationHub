using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.Features.SecurityManager.Authorization
{
    public static class Policies
    {
        public const string CampaignOwner= "CampaignOwner";
        public const string CampaignManagement = "CampaignManagement";
    }
}
