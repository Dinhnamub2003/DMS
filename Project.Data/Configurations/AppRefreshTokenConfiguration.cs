using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class AppRefreshTokenConfiguration : IEntityTypeConfiguration<AppRefreshToken>
    {
        public void Configure(EntityTypeBuilder<AppRefreshToken> builder)
        {
            builder.ToTable(TableNames.RefreshTokens);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.Token)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.JwtId)
                .HasMaxLength(256);

            builder.Property(x => x.Expires)
                .IsRequired();

            builder.Property(x => x.Created)
                .IsRequired();

            builder.Property(x => x.Revoked);

            builder.Property(x => x.ReplacedByToken)
                .HasMaxLength(500);

            builder.Property(x => x.ReasonRevoked)
                .HasMaxLength(250);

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

            // Relationships
            builder.HasOne(x => x.User)
                .WithMany() // Assuming AppUser doesn't have a direct collection of refresh tokens
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade); // If user is deleted, revoke their refresh tokens

            // Indexes for faster lookup
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.Token)
                .IsUnique(); // Ensure token is unique
            builder.HasIndex(x => x.IsDeleted);
        }
    }
}
