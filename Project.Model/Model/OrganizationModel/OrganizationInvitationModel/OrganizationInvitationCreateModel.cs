using System.ComponentModel.DataAnnotations;
using Project.Data.Enum;

namespace Project.Model.Model.OrganizationLink
{
    public class OrganizationInvitationCreateModel
    {
        [Required(ErrorMessage = "Receiver Organization ID is required")]
        public int ReceiverOrganizationId { get; set; }

        [StringLength(1000, ErrorMessage = "Message cannot exceed 1000 characters")]
        public string Message { get; set; }

        [Range(1, 30, ErrorMessage = "Expiry days must be between 1 and 30")]
        public int ExpiryDays { get; set; } = 1; // Mặc định 1 ngày
    }

  
   
}