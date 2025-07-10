using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Project.Data.Abstractions.Entities;

namespace Project.Data.Entity
{
    public class FileUpload : EntityAuditBase<int>
    {
        // Foreign Keys
        public int DocumentId { get; set; }

        [Required]
        [StringLength(255)]
        public string Version { get; set; }

        [Required]
        public string Path { get; set; }
        public string? EncryptedFileName { get; set; }
        public long FileSize { get; set; }

        public bool IsRelatedDoc { get; set; }

        public bool IsEncryptedFile { get; set; }

        public string EncryptedKey { get; set; }

        // Navigation Properties
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }

       
    }
}
