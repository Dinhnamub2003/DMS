using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Enum;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{
    public class OrganizationInvitationViewModel
    {
        public int Id { get; set; }
        public int SenderOrganizationId { get; set; }
        public string SenderOrganizationName { get; set; }
        public int ReceiverOrganizationId { get; set; }
        public string ReceiverOrganizationName { get; set; }
        public int SenderUserId { get; set; }
        public string SenderUserName { get; set; }
        public string SenderUserEmail { get; set; }
        public int? ReceiverUserId { get; set; }
        public string ReceiverUserName { get; set; }
        public string ReceiverUserEmail { get; set; }
        public DateTimeOffset InvitationDate { get; set; }
        public DateTimeOffset ExpiryDate { get; set; }
        public InvitationStatus Status { get; set; }
        public string StatusText { get; set; }
        public DateTimeOffset? AcceptanceDate { get; set; }
        public string Message { get; set; }
        public bool IsCheck { get; set; }
        public bool IsExpired => DateTimeOffset.UtcNow > ExpiryDate;
        public bool CanAccept => Status == InvitationStatus.Pending && !IsExpired;
        public bool CanReject => Status == InvitationStatus.Pending && !IsExpired;
        public bool CanCancel => Status == InvitationStatus.Pending && !IsExpired;

        // Bổ sung thuộc tính này
        public string ExpiryDurationValue { get; set; }
    }

}
