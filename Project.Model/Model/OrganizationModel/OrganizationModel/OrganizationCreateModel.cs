using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.OrganizationModel
{
    public class OrganizationCreateModel
    {
        [Required(ErrorMessage = "Tên tổ chức là bắt buộc.")]
        [StringLength(150, ErrorMessage = "Tên tổ chức không được vượt quá 150 ký tự.")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
        public string Description { get; set; }

        // Mặc định trạng thái khi tạo mới, ví dụ: 1 là Active
        public int Status { get; set; } = 1;
    }
}
