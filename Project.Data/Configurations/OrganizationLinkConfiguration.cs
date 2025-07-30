using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants; // Đảm bảo bạn có file Constants chứa TableNames
using Project.Data.Entity;
using Project.Data.Enum; // Để sử dụng enum LinkStatus

namespace Project.Data.Configurations
{
    internal sealed class OrganizationLinkConfiguration : IEntityTypeConfiguration<OrganizationLink>
    {
        public void Configure(EntityTypeBuilder<OrganizationLink> builder)
        {
            // Tên bảng
            builder.ToTable(TableNames.OrganizationLinks);

            // Khóa chính
            builder.HasKey(x => x.Id);

            // Thuộc tính cơ bản
            builder.Property(x => x.Organization1Id)
                .IsRequired();

            builder.Property(x => x.Organization2Id)
                .IsRequired();

            builder.Property(x => x.LinkDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()"); // Hoặc DateTimeOffset.UtcNow trong code

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(LinkStatus.Active); // Mặc định là Active

            builder.Property(x => x.TerminatedDate)
                .IsRequired(false); // Có thể null

            // Thuộc tính AuditTable
            builder.Property(x => x.CreatedDate)
                .IsRequired();

            builder.Property(x => x.ModifiedDate)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .IsRequired();

            builder.Property(x => x.ModifiedBy)
                .IsRequired();

            // Thuộc tính SoftDelete
            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            // Indexes
            builder.HasIndex(x => x.Organization1Id);
            builder.HasIndex(x => x.Organization2Id);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.LinkDate);

            // Mối quan hệ
            builder.HasOne(ol => ol.Organization1)
                .WithMany(o => o.LinksAsOrganization1)
                .HasForeignKey(ol => ol.Organization1Id)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức nếu là Org1 trong liên kết

            builder.HasOne(ol => ol.Organization2)
                .WithMany(o => o.LinksAsOrganization2)
                .HasForeignKey(ol => ol.Organization2Id)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức nếu là Org2 trong liên kết
        }
    }
}
