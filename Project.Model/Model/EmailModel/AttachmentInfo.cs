using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.EmailModel
{
    public class AttachmentInfo
    {
        public string FileName { get; set; } // Tên hiển thị của file (ví dụ: "document.pdf")
        public string FilePath { get; set; } // Đường dẫn tuyệt đối đến file trên server (ví dụ: "/app/data/attachments/123.pdf")
        public string ContentType { get; set; } // Kiểu MIME của file (ví dụ: "application/pdf", "image/jpeg")
        public string Content { get; set; } // Nội dung của file dưới dạng chuỗi Base64
    }
}
