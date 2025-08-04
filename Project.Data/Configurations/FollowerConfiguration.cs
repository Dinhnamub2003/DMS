using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class FollowerConfiguration : IEntityTypeConfiguration<Follower>
    {
        public void Configure(EntityTypeBuilder<Follower> builder)
        {
            builder.ToTable(TableNames.Followers);

            builder.HasKey(x => x.Id);

            // Foreign Keys
            builder.Property(x => x.UserId)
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
            builder.HasIndex(x => new { x.UserId, x.TrackingBookId });
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.TrackingBookId);

            // Relationships
            builder.HasOne(x => x.User)
                .WithMany(x => x.Followers)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TrackingBook)
                .WithMany(x => x.Followers)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
