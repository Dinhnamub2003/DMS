using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;
namespace Project.Data.Configurations
{
    internal sealed class DocumentFeedbackConfiguration : IEntityTypeConfiguration<DocumentFeedback>
    {
        public void Configure(EntityTypeBuilder<DocumentFeedback> builder)
        {
            builder.ToTable(TableNames.DocumentFeedbacks);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Content)
                .IsRequired();
            builder.Property(x => x.CreatedByName)
             .HasMaxLength(100)
             .IsRequired();

            builder.Property(x => x.UserId)
                .IsRequired();

            builder.Property(x => x.DocumentId)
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
            builder.HasIndex(x => new { x.DocumentId, x.Content });
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.User)
                .WithMany(x => x.DocumentFeedbacks)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Document)
                .WithMany(x => x.DocumentFeedbacks)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

        
        }
    }
}
