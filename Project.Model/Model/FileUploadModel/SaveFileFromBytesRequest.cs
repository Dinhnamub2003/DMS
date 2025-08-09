using System.ComponentModel.DataAnnotations;

namespace Project.Model.Model.FileUploadModel
{
    public class SaveFileFromBytesRequest
    {
        [Required(ErrorMessage = "FileBase64 is required")]
        public string FileBase64 { get; set; } = string.Empty;

        [Required(ErrorMessage = "FileName is required")]
        [StringLength(255, ErrorMessage = "FileName cannot exceed 255 characters")]
        public string FileName { get; set; } = string.Empty;

        [Required(ErrorMessage = "DocumentId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "DocumentId must be greater than 0")]
        public int DocumentId { get; set; }

        public bool IsRelatedDoc { get; set; } = false;

        [StringLength(50, ErrorMessage = "Version cannot exceed 50 characters")]
        public string? Version { get; set; } = "1.0";
    }
}