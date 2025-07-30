using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Data.Entity
{
    [Table("EmailTemplate")]
    public class EmailTemplate
    {
        public static readonly string DELIMITER = ";";

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Keyword { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } // Tên mô tả cho template

        [StringLength(500)]
        public string Description { get; set; } // Mô tả chi tiết về template

        [Required]
        [StringLength(255)]
        public string Subject { get; set; }

        public string ToList { get; set; }

        [StringLength(255)]
        public string CcList { get; set; }

        [StringLength(255)]
        public string BccList { get; set; }

        [Required]
        public string MsgBody { get; set; }

        public bool IsHtml { get; set; }

        public bool Retry { get; set; }

        public bool IsActive { get; set; } // Cho phép tắt/bật template

        [StringLength(1000)]
        public string AvailablePlaceholders { get; set; } // JSON lưu danh sách placeholders có sẵn

        public DateTime CreatedDate { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(100)]
        public string CreatedBy { get; set; }

        [StringLength(100)]
        public string ModifiedBy { get; set; }

        public EmailTemplate()
        {
            Retry = false;
            IsHtml = true;
            IsActive = true;
            CreatedDate = DateTime.Now;
        }
    }
}
