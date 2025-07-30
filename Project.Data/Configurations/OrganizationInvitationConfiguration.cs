using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants; // Đảm bảo bạn có file Constants chứa TableNames
using Project.Data.Entity;
using Project.Data.Enum; // Để sử dụng enum InvitationStatus

namespace Project.Data.Configurations
{
    internal sealed class OrganizationInvitationConfiguration : IEntityTypeConfiguration<OrganizationInvitation>
    {
        public void Configure(EntityTypeBuilder<OrganizationInvitation> builder)
        {
            // Tên bảng
            builder.ToTable(TableNames.OrganizationInvitations);

            // Khóa chính
            builder.HasKey(x => x.Id);

            // Thuộc tính cơ bản
            builder.Property(x => x.SenderOrganizationId)
                .IsRequired();

            builder.Property(x => x.ReceiverOrganizationId)
                .IsRequired();

            builder.Property(x => x.SenderUserId)
                .IsRequired();

            builder.Property(x => x.ReceiverUserId)
                .IsRequired(false); // Có thể null nếu chưa xử lý

            builder.Property(x => x.InvitationDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()"); // Hoặc DateTimeOffset.UtcNow trong code

            builder.Property(x => x.ExpiryDate)
                .IsRequired();

            builder.Property(x => x.Status)
                .IsRequired()
                .HasDefaultValue(InvitationStatus.Pending); // Mặc định là Pending

            builder.Property(x => x.AcceptanceDate)
                .IsRequired(false); // Có thể null

            builder.Property(x => x.Message)
                .HasMaxLength(1000);

            builder.Property(x => x.IsCheck)
                .HasDefaultValue(false);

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
            builder.HasIndex(x => x.SenderOrganizationId);
            builder.HasIndex(x => x.ReceiverOrganizationId);
            builder.HasIndex(x => x.SenderUserId);
            builder.HasIndex(x => x.ReceiverUserId);
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.InvitationDate);
            builder.HasIndex(x => x.ExpiryDate);

            // Mối quan hệ
            builder.HasOne(oi => oi.SenderOrganization)
                .WithMany(o => o.SentInvitations)
                .HasForeignKey(oi => oi.SenderOrganizationId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức gửi nếu có lời mời

            builder.HasOne(oi => oi.ReceiverOrganization)
                .WithMany(o => o.ReceivedInvitations)
                .HasForeignKey(oi => oi.ReceiverOrganizationId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa tổ chức nhận nếu có lời mời

            builder.HasOne(oi => oi.SenderUser)
                .WithMany(u => u.SentInvitations)
                .HasForeignKey(oi => oi.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa người gửi nếu có lời mời

            builder.HasOne(oi => oi.ReceiverUser)
                .WithMany(u => u.HandledInvitations)
                .HasForeignKey(oi => oi.ReceiverUserId)
                .OnDelete(DeleteBehavior.SetNull); // Người xử lý có thể bị xóa, lời mời vẫn tồn tại


            builder.HasMany(oi => oi.InvitationTokens)
               .WithOne(it => it.OrganizationInvitation)
               .HasForeignKey(it => it.InvitationId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
