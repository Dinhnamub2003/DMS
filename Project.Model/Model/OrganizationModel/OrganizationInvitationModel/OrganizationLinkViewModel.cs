using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Enum;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{
    public class OrganizationLinkViewModel
    {
        public int Id { get; set; }
        public int Organization1Id { get; set; }
        public string Organization1Name { get; set; }
        public int Organization2Id { get; set; }
        public string Organization2Name { get; set; }
        public DateTimeOffset LinkDate { get; set; }
        public LinkStatus Status { get; set; }
        public string StatusText { get; set; }
        public DateTimeOffset? TerminatedDate { get; set; }
        public bool IsActive => Status == LinkStatus.Active;
        public bool CanTerminate => Status == LinkStatus.Active;
        public bool CanReactivate => Status == LinkStatus.Inactive;
    }

}
