using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{
    public class OrganizationMemberModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int OrganizationId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string Role { get; set; }

        public DateTime JoinedAt { get; set; }

        public bool IsActive { get; set; }

        public int? InvitedBy { get; set; }

        public string Status { get; set; }

        public string Permissions { get; set; }

        public DateTime? LastActiveAt { get; set; }

        public string Notes { get; set; }

        public DateTime? LeftAt { get; set; }

        public int? RemovedBy { get; set; }

        public string RemovalReason { get; set; }

        public OrganizationMemberModel()
        {
            JoinedAt = DateTime.UtcNow;
            IsActive = true;
            Status = "Active";
            Role = "Member";
        }
    }
}
