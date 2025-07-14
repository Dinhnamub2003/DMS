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
    internal sealed class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.ToTable(TableNames.Users);

            builder.HasKey(x => x.Id);

            // Basic Properties
            builder.Property(x => x.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.LastName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Email)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.Avatar)
                .HasMaxLength(255);

            builder.Property(x => x.Gender)
                .HasDefaultValue(true);

            builder.Property(x => x.Status)
                .HasDefaultValue(1);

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

            // Foreign Keys
            builder.Property(x => x.OrganizationId)
                .IsRequired(false);

            builder.Property(x => x.DeptId)
                .IsRequired(false);

            builder.Property(x => x.RoleId)
                .IsRequired(false);

            // Indexes
            builder.HasIndex(x => x.Email)
                .IsUnique();

            builder.HasIndex(x => x.UserName)
                .IsUnique();

            builder.HasIndex(x => x.RoleId);

            builder.HasIndex(x => x.OrganizationId);

            builder.HasIndex(x => x.DeptId);

            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.Organization)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Department)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.DeptId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(x => x.Role)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.SetNull);

            // Identity relationships
            builder.HasMany(e => e.Claims)
                .WithOne()
                .HasForeignKey(uc => uc.UserId)
                .IsRequired();

            builder.HasMany(e => e.Logins)
                .WithOne()
                .HasForeignKey(ul => ul.UserId)
                .IsRequired();

            builder.HasMany(e => e.Tokens)
                .WithOne()
                .HasForeignKey(ut => ut.UserId)
                .IsRequired();
            builder.HasMany(u => u.Documents)
                .WithOne(d => d.User)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.Cascade); 


            // Custom relationships
            builder.HasMany(e => e.UserPermissions)
                .WithOne(up => up.User)
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.ProvidedPermissions)
                .WithOne(up => up.ProvideUserNavigation)
                .HasForeignKey(up => up.ProvideUser)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.DocumentProcesses)
                .WithOne(ds => ds.User)
                .HasForeignKey(ds => ds.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(e => e.DocumentFeedbacks)
                .WithOne(ds => ds.User)
                .HasForeignKey(ds => ds.UserId)
                .OnDelete(DeleteBehavior.Restrict);

           
        }
    }
}
