using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class DocumentTrackingBookConfiguration : IEntityTypeConfiguration<DocumentTrackingBook>
    {
        public void Configure(EntityTypeBuilder<DocumentTrackingBook> builder)
        {
            builder.ToTable(TableNames.DocumentTrackingBooks);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.DocumentId)
                .IsRequired();

            builder.Property(x => x.TrackingBookId)
                .IsRequired();

            builder.Property(x => x.PublishDate)
                .IsRequired(false);

            builder.Property(x => x.ArriveDate)
                .IsRequired(false);

            builder.Property(x => x.NumberVersion)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(x => x.NumberPage)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(x => x.Signer)
                .IsRequired(false)
                .HasMaxLength(255);

            builder.Property(x => x.Organizations)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Property(x => x.Departments)
                .IsRequired(false)
                .HasMaxLength(300);

            builder.Property(x => x.Receivers)
                .IsRequired(false)
                .HasMaxLength(500);

            builder.Property(x => x.ReferenceTemplate)
                .IsRequired(false)
                .HasMaxLength(500);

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
            builder.HasIndex(x => x.DocumentId);
            builder.HasIndex(x => x.TrackingBookId);
            builder.HasIndex(x => new { x.DocumentId, x.TrackingBookId });
            builder.HasIndex(x => x.PublishDate);
            builder.HasIndex(x => x.ArriveDate);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.Document)
                .WithMany()
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TrackingBook)
                .WithMany(x => x.DocumentTrackingBooks)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
