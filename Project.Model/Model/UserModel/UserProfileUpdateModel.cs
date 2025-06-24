using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.UserModel
{
    public class UserProfileUpdateModel
    {
        [Required(ErrorMessage = "Tên không được để trống")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Họ không được để trống")]
        [StringLength(100, ErrorMessage = "Họ không được vượt quá 100 ký tự")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [StringLength(255, ErrorMessage = "Email không được vượt quá 255 ký tự")]
        public string Email { get; set; }

        [DataType(DataType.Date)]
        public DateTime? Dob { get; set; }

        public bool Gender { get; set; }

        // Có thể cho phép user tự chọn organization/department hoặc không
        // Tùy thuộc vào business logic của bạn
        public int? OrganizationId { get; set; }
        public int? DeptId { get; set; }
    }
}
