// Project.Data.Configurations/NotificationConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants; // Sử dụng TableNames
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable(TableNames.Notifications); // Sẽ định nghĩa TableNames.Notifications sau

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.Type)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Message)
                .HasMaxLength(1000) // Có thể điều chỉnh độ dài
                .IsRequired();

            builder.Property(x => x.IsRead)
                .HasDefaultValue(false);

            builder.Property(x => x.RelatedEntityId)
                .IsRequired(false);

            builder.Property(x => x.RelatedEntityType)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.Link)
                .HasMaxLength(500)
                .IsRequired(false);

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
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.IsRead);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.User)
                .WithMany() // Notification không cần là collection trong AppUser
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade); // Khi user bị xóa, thông báo cũng xóa theo
        }
    }
}
