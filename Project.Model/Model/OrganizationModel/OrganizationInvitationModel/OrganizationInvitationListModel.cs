using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{
    public class OrganizationInvitationListModel
    {
        public List<OrganizationInvitationViewModel> SentInvitations { get; set; } = new();
        public List<OrganizationInvitationViewModel> ReceivedInvitations { get; set; } = new();
        public int TotalSent { get; set; }
        public int TotalReceived { get; set; }
        public int PendingSent { get; set; }
        public int PendingReceived { get; set; }
    }
}
