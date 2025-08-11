using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
    {
        public void Configure(EntityTypeBuilder<AppRole> builder)
        {
            builder.ToTable(TableNames.Roles);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Name)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.DisplayName)
                .HasMaxLength(500);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            // Audit Properties
            builder.Property(x => x.CreatedDate)
                .IsRequired();

            builder.Property(x => x.ModifiedDate)
                .IsRequired();

            builder.Property(x => x.IsCustom)
    .HasDefaultValue(false); // Mặc định là role hệ thống

            builder.Property(x => x.CreatedBy)
                .IsRequired();

            builder.Property(x => x.ModifiedBy)
                .IsRequired();

            // Soft Delete Properties
            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            // Indexes
            // builder.HasIndex(x => x.Name) // Dòng này đã được comment/xóa
            //     .IsUnique();             // Dòng này đã được comment/xóa

            builder.HasIndex(x => x.CreatedDate);

            // Identity relationships
            builder.HasMany(e => e.Claims)
                .WithOne()
                .HasForeignKey(rc => rc.RoleId)
                .IsRequired();

            // Custom relationships
            builder.HasMany(e => e.Users)
                .WithOne(u => u.Role)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(e => e.RolePermissions)
                .WithOne(rp => rp.Role)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // NEW: Cấu hình mối quan hệ với Organization
            builder.HasOne(x => x.Organization)
                .WithMany(o => o.Roles) // Giả định có một collection 'Roles' trong Organization
                .HasForeignKey(x => x.OrganizationId)
                .IsRequired(false) // Cho phép OrganizationId là null
                .OnDelete(DeleteBehavior.SetNull); // Khi Organization bị xóa, OrganizationId trong AppRole sẽ được đặt thành null
        }
    }
}