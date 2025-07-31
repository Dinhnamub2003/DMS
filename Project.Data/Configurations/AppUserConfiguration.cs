using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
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
                .HasForeignKey(ds => ds.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.DocumentFeedbacks)
                .WithOne(ds => ds.User)
                .HasForeignKey(ds => ds.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // NEW: Relationships for OrganizationInvitation
            builder.HasMany(u => u.SentInvitations)
                .WithOne(oi => oi.SenderUser)
                .HasForeignKey(oi => oi.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict); // Không xóa người gửi nếu có lời mời

            builder.HasMany(u => u.HandledInvitations)
                .WithOne(oi => oi.ReceiverUser)
                .HasForeignKey(oi => oi.ReceiverUserId)
                .OnDelete(DeleteBehavior.SetNull); // Người xử lý có thể bị xóa, lời mời vẫn tồn tại



            builder.HasMany(u => u.SentInvitationTokens)
               .WithOne(it => it.SenderUser)
               .HasForeignKey(it => it.SenderUserId)
               .OnDelete(DeleteBehavior.Restrict); // Không xóa người gửi nếu còn token liên quan

            builder.HasMany(u => u.UsedInvitationTokens)
                .WithOne(it => it.UsedByUser)
                .HasForeignKey(it => it.UsedBy)
                .OnDelete(DeleteBehavior.SetNull);


        }
    }
}
