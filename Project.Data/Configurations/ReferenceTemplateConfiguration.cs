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
                .IsRequired()
                .HasConversion<int>();
                
            builder.Property(x => x.TemplateReferenceNumber)
                .IsRequired()
                .HasMaxLength(255);
            builder.Property(x => x.ValueReferenceNumber)
                          .IsRequired()
                          .HasMaxLength(255);
            // Foreign Key Properties
            builder.Property(x => x.TrackingBookId)
                .IsRequired();
            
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
            builder.HasIndex(x => x.TrackingBookId);
            builder.HasIndex(x => new { x.TrackingBookId, x.NumberingType });
            builder.HasIndex(x => x.CreatedDate);
            builder.HasIndex(x => x.ModifiedDate);

            // Relationships
            // 1. TrackingBook relationship (n-1: nhiều ReferenceTemplate thuộc về 1 TrackingBook)
            builder.HasOne(x => x.TrackingBook)
                .WithMany() // TrackingBook không có navigation property cho ReferenceTemplate
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. DocumentTrackingBook relationship (1:N - 1 ReferenceTemplate có thể được sử dụng bởi nhiều DocumentTrackingBook)
            builder.HasMany(x => x.DocumentTrackingBooks)
                .WithOne(x => x.ReferenceTemplate)
                .HasForeignKey(x => x.ReferenceTemplateId)
                .OnDelete(DeleteBehavior.SetNull);

        }
    }
}
