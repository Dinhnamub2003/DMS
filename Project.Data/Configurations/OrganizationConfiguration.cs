using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.ToTable(TableNames.Organizations);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(500);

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

            // Indexes
            builder.HasIndex(x => x.Name);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasMany(x => x.Departments)
                .WithOne(x => x.Organization)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Users)
                .WithOne(x => x.Organization)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(x => x.Documents)
                .WithOne(x => x.Organization)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // NEW: Relationships for OrganizationInvitation
            builder.HasMany(o => o.SentInvitations)
                .WithOne(oi => oi.SenderOrganization)
                .HasForeignKey(oi => oi.SenderOrganizationId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức gửi nếu có lời mời

            builder.HasMany(o => o.ReceivedInvitations)
                .WithOne(oi => oi.ReceiverOrganization)
                .HasForeignKey(oi => oi.ReceiverOrganizationId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức nhận nếu có lời mời

            // NEW: Relationships for OrganizationLink
            builder.HasMany(o => o.LinksAsOrganization1)
                .WithOne(ol => ol.Organization1)
                .HasForeignKey(ol => ol.Organization1Id)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức nếu là Org1 trong liên kết

            builder.HasMany(o => o.LinksAsOrganization2)
                .WithOne(ol => ol.Organization2)
                .HasForeignKey(ol => ol.Organization2Id)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức nếu là Org2 trong liên kết

            // THÊM VÀO ĐÂY: Cấu hình cho OrganizationRoles
            //builder.HasMany(o => o.OrganizationRoles)
            //    .WithOne(or => or.Organization)
            //    .HasForeignKey(or => or.OrganizationId)
            //    .OnDelete(DeleteBehavior.Cascade); // Khi một Organization bị xóa, các OrganizationRole liên quan cũng sẽ bị xóa.
        }
    }
}
