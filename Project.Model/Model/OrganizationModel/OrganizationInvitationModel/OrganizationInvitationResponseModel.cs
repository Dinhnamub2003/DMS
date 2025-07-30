using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{
    public class OrganizationInvitationResponseModel
    {
        [Required(ErrorMessage = "Invitation ID is required")]
        public int InvitationId { get; set; }


        [Required(ErrorMessage = "Action is required")]
        public InvitationAction Action { get; set; }


        [Required(ErrorMessage = "Token is required")]
        public string Token { get; set; }




        [StringLength(500, ErrorMessage = "Response message cannot exceed 500 characters")]
        public string ResponseMessage { get; set; }
    }

    public enum InvitationAction
    {
        Accept = 1,
        Reject = 2,
        Cancel = 3
    }
}
