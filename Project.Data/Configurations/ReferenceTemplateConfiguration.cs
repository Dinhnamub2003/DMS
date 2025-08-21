using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class ReferenceTemplateConfiguration : IEntityTypeConfiguration<ReferenceTemplate>
    {
        public void Configure(EntityTypeBuilder<ReferenceTemplate> builder)
        {
            builder.ToTable(TableNames.ReferenceTemplates);

            builder.HasKey(x => x.Id);
            // Properties
            builder.Property(x => x.NumberingType)
                .IsRequired();
            builder.Property(x => x.TemplateReferenceNumber)
                .IsRequired();
            // Loại bỏ ValueReferenceNumber và DocumentTrackingBookId - không còn cần thiết
            
            // Audit Properties
            builder.Property(x => x.CreatedDate)
                .IsRequired();

            builder.Property(x => x.ModifiedDate)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .IsRequired();

            builder.Property(x => x.ModifiedBy)
                .IsRequired();

            // Soft Delete Properties
            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            // Indexes - Cập nhật để chỉ còn NumberingType
            builder.HasIndex(x => x.NumberingType);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships - Cập nhật để liên kết với DocumentTrackingBook (1:N)
            builder.HasMany(x => x.DocumentTrackingBooks)
                .WithOne(x => x.ReferenceTemplate)
                .HasForeignKey(x => x.ReferenceTemplateId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
