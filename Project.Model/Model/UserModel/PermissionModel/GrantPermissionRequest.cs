using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.UserModel.PermissionModel
{
    public class GrantPermissionRequest
    {
        [Required(ErrorMessage = "Target User ID là bắt buộc")]
        public int TargetUserId { get; set; }

        [Required(ErrorMessage = "Permission ID là bắt buộc")]
        public int PermissionId { get; set; }

        public DateTime? ToDatetime { get; set; }

        public bool IsForever { get; set; }

        [MaxLength(500, ErrorMessage = "Lý do không được vượt quá 500 ký tự")]
        public string Reason { get; set; }
    }





}
