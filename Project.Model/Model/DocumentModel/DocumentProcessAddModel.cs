using Project.Data.Enum;
using System.ComponentModel.DataAnnotations;

namespace Project.Model.Model.DocumentModel
{
    /// <summary>
    /// Model để thêm mới document process
    /// </summary>
    public class DocumentProcessAddModel
    {
        [Required]
        public ProcessStatus? Status { get; set; }
   
        public string? DocumentName { get; set; }

        public int UserNameId { get; set; }

        public int? TargetNameId { get; set; }

        public string? Request { get; set; }

        [Required]
        public int CreatedBy { get; set; }
        
        [Required]
        public int DocumentShareId { get; set; }
    }
}
