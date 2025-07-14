using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.UserModel.PermissionModel
{






    public class UserPermissionViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserFullName { get; set; }
        public string UserEmail { get; set; }
        public int PermissionId { get; set; }
        public string PermissionName { get; set; }
        public string PermissionDescription { get; set; }
        public int GrantedBy { get; set; }
        public string GrantedByName { get; set; }
        public DateTime GrantedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsForever { get; set; }
        public bool IsActive { get; set; }

        // Computed properties
        public bool IsExpired => !IsForever && ExpiryDate.HasValue && ExpiryDate <= DateTime.Now;
        public int? DaysUntilExpiry => IsForever ? null : ExpiryDate?.Subtract(DateTime.Now).Days;
        public string Status => IsActive ? (IsExpired ? "Hết hạn" : "Hoạt động") : "Đã thu hồi";
        public string ExpiryText => IsForever ? "Vĩnh viễn" : ExpiryDate?.ToString("dd/MM/yyyy HH:mm") ?? "Không xác định";
        public string ExpiryStatus
        {
            get
            {
                if (!IsActive) return "Đã thu hồi";
                if (IsExpired) return "Hết hạn";
                if (IsForever) return "Vĩnh viễn";
                if (DaysUntilExpiry <= 7) return "Sắp hết hạn";
                return "Hoạt động";
            }
        }


    }
}



    
