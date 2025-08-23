using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum DocumentStatus
    {
        [Display(Name = "Khởi tạo")]
        Create = 1, // Tạo công văn
        [Display(Name = "Phê duyệt")]
        Processing = 2, // Submit document
        [Display(Name = "Đã ký")]
        Signed = 3, // Ký
        [Display(Name = "Ban hành")]
        Published = 4, // Insert document transfer
        [Display(Name = "Lưu sổ")]
        SaveTrackingBook = 5, // Lưu vào sổ
        [Display(Name = "Gắn số ký hiệu")]
        AddSymbolNumber = 6
    }
}
