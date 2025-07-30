using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Data.Abstractions.Entities;
using Project.Data.Enum;

namespace Project.Data.Entity
{
    public class OrganizationInvitation : EntityAuditBase<int> // Kế thừa EntityAuditBase để có IAuditTable và ISoftDelete
    {
        [Required]
        public int SenderOrganizationId { get; set; } // ID của tổ chức gửi lời mời
        [Required]
        public int ReceiverOrganizationId { get; set; } // ID của tổ chức nhận lời mời
        [Required]
        public int SenderUserId { get; set; } // ID của người dùng đã gửi lời mời (trong tổ chức gửi)
        public int? ReceiverUserId { get; set; } // ID của người dùng đã chấp nhận/từ chối lời mời(trong tổ chức nhận), có thể null nếu chưa xử lý
        public DateTimeOffset InvitationDate { get; set; } = DateTimeOffset.UtcNow; // Thời gian gửi lời mời
        public DateTimeOffset ExpiryDate { get; set; } // Thời gian hết hạn của lời mời
        public InvitationStatus Status { get; set; }
        public DateTimeOffset? AcceptanceDate { get; set; } // Thời gian lời mời được chấp nhận (null nếu chưa chấp nhận)
        [StringLength(1000)]
        public string Message { get; set; } // Tin nhắn kèm theo lời mời (tùy chọn)

        public bool IsCheck { get; set; } // Thuộc tính mới: Kiểm tra xem lời mời đã được xem/xử lý chưa

        // Navigation Properties
        [ForeignKey("SenderOrganizationId")]
        public virtual Organization SenderOrganization { get; set; }
        [ForeignKey("ReceiverOrganizationId")]
        public virtual Organization ReceiverOrganization { get; set; }
        [ForeignKey("SenderUserId")]
        public virtual AppUser SenderUser { get; set; }
        [ForeignKey("ReceiverUserId")]
        public virtual AppUser ReceiverUser { get; set; }



        public virtual ICollection<InvitationToken> InvitationTokens { get; set; } = new List<InvitationToken>(); // Các token liên quan đến lời mời này
    }
}
