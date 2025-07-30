using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Entity;
using Project.Data.Constants; // Đảm bảo bạn có lớp TableNames và hằng số EmailTemplates

namespace Project.Data.Configurations
{
    internal sealed class EmailTemplateConfiguration : IEntityTypeConfiguration<EmailTemplate>
    {
        public void Configure(EntityTypeBuilder<EmailTemplate> builder)
        {
            // Cấu hình tên bảng
            builder.ToTable(TableNames.EmailTemplates);

            // Cấu hình khóa chính
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id)
                   .ValueGeneratedOnAdd(); // Tự động tăng giá trị cho Id

            // Cấu hình Keyword
            builder.Property(x => x.Keyword)
                   .HasMaxLength(100)
                   .IsRequired();
            builder.HasIndex(x => x.Keyword)
                   .IsUnique(); // Đảm bảo Keyword là duy nhất

            // Cấu hình Name
            builder.Property(x => x.Name)
                   .HasMaxLength(255)
                   .IsRequired();

            // Cấu hình Description
            builder.Property(x => x.Description)
                   .HasMaxLength(500);

            // Cấu hình Subject
            builder.Property(x => x.Subject)
                   .HasMaxLength(255)
                   .IsRequired();

            // Cấu hình ToList (không có StringLength nên mặc định là nvarchar(max))
            builder.Property(x => x.ToList);

            // Cấu hình CcList
            builder.Property(x => x.CcList)
                   .HasMaxLength(255);

            // Cấu hình BccList
            builder.Property(x => x.BccList)
                   .HasMaxLength(255);

            // Cấu hình MsgBody (không có StringLength nên mặc định là nvarchar(max))
            builder.Property(x => x.MsgBody)
                   .IsRequired();

            // Cấu hình IsHtml
            builder.Property(x => x.IsHtml)
                   .HasDefaultValue(true); // Mặc định là true như trong constructor

            // Cấu hình Retry
            builder.Property(x => x.Retry)
                   .HasDefaultValue(false); // Mặc định là false như trong constructor

            // Cấu hình IsActive
            builder.Property(x => x.IsActive)
                   .HasDefaultValue(true); // Mặc định là true như trong constructor

            // Cấu hình AvailablePlaceholders
            builder.Property(x => x.AvailablePlaceholders)
                   .HasMaxLength(1000);

            // Cấu hình CreatedDate (non-nullable, không cần HasDefaultValueSql nếu để ứng dụng tự gán)
            builder.Property(x => x.CreatedDate)
                   .IsRequired();

            // Cấu hình ModifiedDate (nullable)
            builder.Property(x => x.ModifiedDate);

            // Cấu hình CreatedBy
            builder.Property(x => x.CreatedBy)
                   .HasMaxLength(100);

            // Cấu hình ModifiedBy
            builder.Property(x => x.ModifiedBy)
                   .HasMaxLength(100);
        }
    }
}
