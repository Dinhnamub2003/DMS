using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class OrganizationRoleConfiguration : IEntityTypeConfiguration<OrganizationRole>
    {
        public void Configure(EntityTypeBuilder<OrganizationRole> builder)
        {
            builder.ToTable(TableNames.OrganizationRole); // Sử dụng tên bảng đã định nghĩa

            builder.HasKey(x => x.Id);

            // Cấu hình khóa ngoại cho Organization
            builder.HasOne(x => x.Organization)
                .WithMany(o => o.OrganizationRoles) // Thêm collection này vào Organization
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Cascade); // Khi Organization bị xóa, các OrganizationRole liên quan cũng bị xóa

            // Cấu hình khóa ngoại cho AppRole
            builder.HasOne(x => x.Role)
                .WithMany() // AppRole không cần collection ngược lại về OrganizationRole nếu nó chỉ được dùng để liên kết
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Cascade); // Khi AppRole (custom role) bị xóa, các OrganizationRole liên quan cũng bị xóa

            // Đảm bảo mỗi cặp OrganizationId và RoleId là duy nhất
            builder.HasIndex(x => new { x.OrganizationId, x.RoleId }).IsUnique();

            // Audit Properties
            builder.Property(x => x.CreatedDate).IsRequired();
            builder.Property(x => x.ModifiedDate).IsRequired();
            builder.Property(x => x.CreatedBy).IsRequired();
            builder.Property(x => x.ModifiedBy).IsRequired();
        }
    }
}
