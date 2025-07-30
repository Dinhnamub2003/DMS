using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants; // Đảm bảo bạn có file Constants chứa TableNames
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class InvitationTokenConfiguration : IEntityTypeConfiguration<InvitationToken>
    {
        public void Configure(EntityTypeBuilder<InvitationToken> builder)
        {
            // Tên bảng
            builder.ToTable(TableNames.InvitationTokens); // Đảm bảo TableNames.InvitationTokens được định nghĩa

            // Khóa chính
            builder.HasKey(x => x.Id);

            // Thuộc tính cơ bản
            builder.Property(x => x.Token)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.InvitationId)
                .IsRequired();

            builder.Property(x => x.SenderUserId)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.ExpiresAt)
                .IsRequired();

            builder.Property(x => x.IsUsed)
                .HasDefaultValue(false);

            builder.Property(x => x.UsedAt)
                .IsRequired(false); // Có thể null

            builder.Property(x => x.UsedBy)
                .IsRequired(false); // Có thể null

            builder.Property(x => x.InvitationType)
                .HasMaxLength(50)
                .HasDefaultValue("OrganizationLink")
                .IsRequired(); // Đảm bảo luôn có giá trị mặc định nếu không được cung cấp

            // Indexes
            builder.HasIndex(x => x.Token)
                .IsUnique(); // Token thường là duy nhất

            builder.HasIndex(x => x.InvitationId);
            builder.HasIndex(x => x.SenderUserId);
            builder.HasIndex(x => x.UsedBy);
            builder.HasIndex(x => x.ExpiresAt);
            builder.HasIndex(x => x.IsUsed);

            // Mối quan hệ
            // Mối quan hệ với OrganizationInvitation
            builder.HasOne(it => it.OrganizationInvitation)
                .WithMany(oi => oi.InvitationTokens) // Cần thêm ICollection<InvitationToken> vào OrganizationInvitation
                .HasForeignKey(it => it.InvitationId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa lời mời nếu còn token liên quan

            // Mối quan hệ với AppUser (SenderUser)
            builder.HasOne(it => it.SenderUser)
                .WithMany(u => u.SentInvitationTokens) // Cần thêm ICollection<InvitationToken> vào AppUser
                .HasForeignKey(it => it.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa người gửi nếu còn token liên quan

            // Mối quan hệ với AppUser (UsedByUser)
            builder.HasOne(it => it.UsedByUser)
                .WithMany(u => u.UsedInvitationTokens) // Cần thêm ICollection<InvitationToken> vào AppUser
                .HasForeignKey(it => it.UsedBy)
                .OnDelete(DeleteBehavior.SetNull); // Người dùng đã sử dụng có thể bị xóa, token vẫn tồn tại (UsedBy sẽ null)




        }
    }
}
