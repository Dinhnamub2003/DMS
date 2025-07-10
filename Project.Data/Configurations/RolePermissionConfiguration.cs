using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.ToTable(TableNames.RolePermissions);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.RoleName)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.PermissionName)
                .HasMaxLength(500)
                .IsRequired();

            

            // Foreign Keys
            builder.Property(x => x.RoleId)
                .IsRequired();

            builder.Property(x => x.PermissionId)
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
            builder.HasIndex(x => new { x.RoleId, x.PermissionId })
                .IsUnique();

            builder.HasIndex(x => x.RoleId);
            builder.HasIndex(x => x.PermissionId);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.Role)
                .WithMany(x => x.RolePermissions)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Permission)
                .WithMany(x => x.RolePermissions)
                .HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
