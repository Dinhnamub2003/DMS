using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class InvitationToken
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Token { get; set; }

        [Required]
        public int InvitationId { get; set; }

        [Required]
        public int SenderUserId { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;

        public DateTime? UsedAt { get; set; }

        public int? UsedBy { get; set; }

        [StringLength(50)]
        public string InvitationType { get; set; } = "OrganizationLink";

        // Navigation Properties
        [ForeignKey("InvitationId")]
        public virtual OrganizationInvitation OrganizationInvitation { get; set; }

        [ForeignKey("SenderUserId")]
        public virtual AppUser SenderUser { get; set; }

        [ForeignKey("UsedBy")]
        public virtual AppUser UsedByUser { get; set; }
    }
}
