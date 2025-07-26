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
            // Foreign Keys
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

            // Indexes
            builder.HasIndex(x => new { x.TrackingBookId, x.NumberingType });
            builder.HasIndex(x => x.NumberingType);
            builder.HasIndex(x => x.TrackingBookId);

            // Relationships
            builder.HasOne(x => x.TrackingBook)
                .WithMany(x => x.ReferenceTemplates)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
