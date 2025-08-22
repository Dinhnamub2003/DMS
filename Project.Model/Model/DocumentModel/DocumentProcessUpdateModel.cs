using Project.Data.Enum;
using System.ComponentModel.DataAnnotations;

namespace Project.Model.Model.DocumentModel
{
    public class DocumentProcessUpdateModel
    {
        public int DocumentShareId { get; set; }

        public ProcessStatus? Status { get; set; }

        public int? TargetNameId { get; set; }

        public string? Request { get; set; }
    }
}
