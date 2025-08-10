using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.Model.FileUploadModel
{
    public class FileUploadViewModel
    {
        public int Id {  get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string Version { get; set; }
        public bool IsRelated { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset ModifiedDate { get; set; }
        public string ViewUrl { get; set; }
    }

}
