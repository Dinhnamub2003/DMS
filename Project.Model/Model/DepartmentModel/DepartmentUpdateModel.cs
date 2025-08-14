using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.DepartmentModel
{
    public class DepartmentUpdateModel
    {
        [Required(ErrorMessage = "ID phòng ban là bắt buộc")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên phòng ban là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên phòng ban không được vượt quá 100 ký tự")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Tổ chức là bắt buộc")]
        public int OrganizationId { get; set; }

        public int Status { get; set; }
        // OrganizationId thường không được cập nhật trực tiếp qua đây,
        // nếu có nhu cầu thì thêm vào.
    }
}
