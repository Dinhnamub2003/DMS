using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class TrackingBookCategoryConfiguration : IEntityTypeConfiguration<TrackingBookCategory>
    {
        public void Configure(EntityTypeBuilder<TrackingBookCategory> builder)
        {
            builder.ToTable(TableNames.TrackingBookCategories);

            builder.HasKey(x => x.Id);

            // Foreign Keys
            builder.Property(x => x.CategoryId)
                .IsRequired();

            builder.Property(x => x.CurrentNumber)
                .IsRequired();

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
            builder.HasIndex(x => new { x.CategoryId, x.TrackingBookId });
            builder.HasIndex(x => x.CategoryId);
            builder.HasIndex(x => x.TrackingBookId);

            // Relationships
            builder.HasOne(x => x.Category)
                .WithMany(x => x.TrackingBookCategories)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TrackingBook)
                .WithMany(x => x.TrackingBookCategories)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
