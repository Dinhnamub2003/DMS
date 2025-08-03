using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.FileUploadModel
{
    public class FileUploadViewModel
    {
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string Version { get; set; }
        public bool IsRelated { get; set; }
        public string? Base64Content { get; set; } // Chỉ phục vụ cho trả về API
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
    }

}
