using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class TrackingBookConfiguration : IEntityTypeConfiguration<TrackingBook>
    {
        public void Configure(EntityTypeBuilder<TrackingBook> builder)
        {
            builder.ToTable(TableNames.TrackingBooks);

            builder.HasKey(x => x.Id);

            // Foreign Keys
            builder.Property(x => x.Name)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired();

            builder.Property(x => x.Type)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.StartNumber)
                .IsRequired();

            builder.Property(x => x.DisplayOrderNumber)
                .IsRequired();

            builder.Property(x => x.ResetBook)
                .IsRequired();

            builder.Property(x => x.StartDate)
                .IsRequired();

            builder.Property(x => x.EndDate)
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
            builder.HasIndex(x => new { x.OrganizationId, x.Type });
            builder.HasIndex(x => x.OrganizationId);
            builder.HasIndex(x => x.Type);
            builder.HasIndex(x => x.StartDate);
            builder.HasIndex(x => x.DisplayOrderNumber);
            builder.HasIndex(x => x.StartNumber);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.Organization)
                .WithMany(x => x.TrackingBooks)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.ReferenceTemplates)
                .WithOne(x => x.TrackingBook)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasMany(x => x.Followers)
                .WithOne(x => x.TrackingBook)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.Administrators)
                .WithOne(x => x.TrackingBook)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.TrackingBookCategories)
                .WithOne(x => x.TrackingBook)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.DocumentTrackingBooks)
                .WithOne(x => x.TrackingBook)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.TrackingBookNumbers)
                .WithOne(x => x.TrackingBook)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
