using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationInvitationModel
{


    public class InvitationTokenModel
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public int InvitationId { get; set; }
        public int SenderUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public DateTime? UsedAt { get; set; }
        public int? UsedBy { get; set; }
        public string InvitationType { get; set; }

        // Thông tin bổ sung từ invitation
        public string OrganizationName { get; set; }
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }

        // Kiểm tra token còn hợp lệ không
        public bool IsValid => !IsUsed && ExpiresAt > DateTime.UtcNow;

        // Thời gian còn lại của token (tính bằng giờ)
        public double HoursUntilExpiry => IsValid ? (ExpiresAt - DateTime.UtcNow).TotalHours : 0;
    }
    //public class InvitationTokenModel
    //{
    //    [Key]
    //    public int Id { get; set; }

    //    [Required]
    //    public string Token { get; set; }

    //    [Required]
    //    public int OrganizationId { get; set; }

    //    [Required]
    //    [EmailAddress]
    //    public string Email { get; set; }

    //    [Required]
    //    public int InvitedBy { get; set; }

    //    public DateTime CreatedAt { get; set; }

    //    public DateTime ExpiresAt { get; set; }

    //    public bool IsUsed { get; set; }

    //    public DateTime? UsedAt { get; set; }

    //    public int? UsedBy { get; set; }

    //    public string Role { get; set; }

    //    public string InvitationType { get; set; }

    //    public string Status { get; set; }

    //    public string Notes { get; set; }

    //    public InvitationTokenModel()
    //    {
    //        Token = Guid.NewGuid().ToString();
    //        CreatedAt = DateTime.UtcNow;
    //        ExpiresAt = DateTime.UtcNow.AddDays(7);
    //        IsUsed = false;
    //        Status = "Pending";
    //        InvitationType = "Organization";
    //    }
    //}
}
