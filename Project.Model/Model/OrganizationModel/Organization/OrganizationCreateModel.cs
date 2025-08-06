using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.OrganizationModel.Organization
{
    public class OrganizationCreateModel
    {
        [Required(ErrorMessage = "Tên tổ chức là bắt buộc.")]
        [StringLength(100, ErrorMessage = "Tên tổ chức không được vượt quá 100 ký tự.")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
        public string Description { get; set; }

        public int Status { get; set; } = 1; // Mặc định là trạng thái hoạt động (ví dụ: 1 = Active)
    }
}
