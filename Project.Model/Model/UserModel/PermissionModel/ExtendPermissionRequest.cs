using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.UserModel.PermissionModel
{
    public class ExtendPermissionRequest
    {
        [Required(ErrorMessage = "User ID là bắt buộc")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Permission ID là bắt buộc")]
        public int PermissionId { get; set; }

        public DateTime? NewToDatetime { get; set; }

        public bool MakeForever { get; set; }
    }
}
