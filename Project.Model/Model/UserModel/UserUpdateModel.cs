using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.UserModel
{
    public class UserUpdateModel
    {
        [Required(ErrorMessage = "ID người dùng là bắt buộc")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Họ là bắt buộc")]
        [StringLength(50, ErrorMessage = "Họ không được vượt quá 50 ký tự")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Tên là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên không được vượt quá 50 ký tự")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        public string Email { get; set; }

        public DateTime? Dob { get; set; }

        public bool Gender { get; set; } = true; // true = Nam, false = Nữ

        public int Status { get; set; }

        // Foreign Keys
        [Required(ErrorMessage = "Tổ chức là bắt buộc")]
        public int OrganizationId { get; set; }
        
        public int? DeptId { get; set; }
        
        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        public int RoleId { get; set; }
    }
}
