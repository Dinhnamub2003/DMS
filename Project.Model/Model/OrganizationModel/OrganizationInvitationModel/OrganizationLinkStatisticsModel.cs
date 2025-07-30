using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{
    public class OrganizationLinkStatisticsModel
    {
        public int TotalActiveLinks { get; set; }
        public int TotalInactiveLinks { get; set; }
        public int TotalTerminatedLinks { get; set; }
        public int PendingInvitations { get; set; }
        public int AcceptedInvitations { get; set; }
        public int RejectedInvitations { get; set; }
        public int ExpiredInvitations { get; set; }
        public List<OrganizationLinkViewModel> RecentLinks { get; set; } = new();
        public List<OrganizationInvitationViewModel> RecentInvitations { get; set; } = new();
    }
    
}
