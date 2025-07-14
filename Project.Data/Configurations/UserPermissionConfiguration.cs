using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
    {
        public void Configure(EntityTypeBuilder<UserPermission> builder)
        {
            builder.ToTable(TableNames.UserPermissions);

            builder.HasKey(x => x.Id);

            // Foreign Keys
            builder.Property(x => x.PermissionId)
                .IsRequired();

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.ProvideUser)
                .IsRequired();

            // Permission validity properties
            builder.Property(x => x.FromDatetime)
                .IsRequired();

            builder.Property(x => x.ToDatetime)
                .IsRequired(false);

            builder.Property(x => x.IsForever)
                .HasDefaultValue(false);

            builder.Property(x => x.IsExpired)
                .HasDefaultValue(false);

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
            builder.HasIndex(x => new { x.UserId, x.PermissionId });
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.PermissionId);
            builder.HasIndex(x => x.ProvideUser);
            builder.HasIndex(x => x.FromDatetime);
            builder.HasIndex(x => x.ToDatetime);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.User)
                .WithMany(x => x.UserPermissions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Permission)
                .WithMany(x => x.UserPermissions)
                .HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.ProvideUserNavigation)
    .WithMany(x => x.ProvidedPermissions)
    .HasForeignKey(x => x.ProvideUser)
    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
