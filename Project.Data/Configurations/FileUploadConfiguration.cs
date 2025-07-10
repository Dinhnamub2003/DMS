using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class FileUploadConfiguration : IEntityTypeConfiguration<FileUpload>
    {
        public void Configure(EntityTypeBuilder<FileUpload> builder)
        {
            builder.ToTable(TableNames.FileUploads);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Version)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.Path)
                .IsRequired();

            builder.Property(x => x.EncryptedFileName)
                .IsRequired();
            builder.Property(x => x.FileSize)
                .IsRequired();

            builder.Property(x => x.IsRelatedDoc)
                .HasDefaultValue(false);

            builder.Property(x => x.IsEncryptedFile)
                .HasDefaultValue(false);

            builder.Property(x => x.EncryptedKey);

            // Foreign Keys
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
            builder.HasIndex(x => x.DocumentId);
            builder.HasIndex(x => x.Version);
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.Document)
                .WithMany(x => x.FileUploads)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
