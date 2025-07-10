using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable(TableNames.Departments);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Status)
                .HasDefaultValue(1);

            builder.Property(x => x.OrganizationId)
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
            builder.HasIndex(x => x.OrganizationId);
            builder.HasIndex(x => x.Name);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.Organization)
                .WithMany(x => x.Departments)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Categories)
                .WithOne(x => x.Department)
                .HasForeignKey(x => x.DeptId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Users)
                .WithOne(x => x.Department)
                .HasForeignKey(x => x.DeptId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(x => x.Documents)
                .WithOne(x => x.Department)
                .HasForeignKey(x => x.DeptId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
