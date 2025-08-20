using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class TrackingBookNumberConfiguration : IEntityTypeConfiguration<TrackingBookNumber>
    {
        public void Configure(EntityTypeBuilder<TrackingBookNumber> builder)
        {
            builder.ToTable(TableNames.TrackingBookNumbers);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.TrackingBookId)
                .IsRequired();

            builder.Property(x => x.ExpriedDate)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired(false);

            builder.Property(x => x.Number)
                .IsRequired();

            builder.Property(x => x.UserId)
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
            builder.HasIndex(x => x.TrackingBookId);
            builder.HasIndex(x => x.ExpriedDate);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.CreatedDate);
            builder.HasIndex(x => new { x.TrackingBookId, x.Number })
                   .IsUnique();

            // Relationships
            builder.HasOne(x => x.TrackingBook)
                .WithMany(x => x.TrackingBookNumbers)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
