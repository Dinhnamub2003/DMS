using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class DocumentTrackingBookConfiguration : IEntityTypeConfiguration<DocumentTrackingBook>
    {
        public void Configure(EntityTypeBuilder<DocumentTrackingBook> builder)
        {
            builder.ToTable(TableNames.DocumentTrackingBooks, t =>
            {
                t.HasCheckConstraint("CK_DocumentTrackingBook_ValidForeignKeys", "DocumentId > 0 AND TrackingBookId > 0");
                t.HasCheckConstraint("CK_DocumentTrackingBook_ValidNumbers", "NumberPage IS NULL OR NumberPage > 0");
                t.HasCheckConstraint("CK_DocumentTrackingBook_ValidArriveNumber", "ArriveNumber IS NULL OR ArriveNumber > 0");
                t.HasCheckConstraint("CK_DocumentTrackingBook_ValidReferenceTemplate", "ReferenceTemplateId IS NULL OR ReferenceTemplateId > 0");
                t.HasCheckConstraint("CK_DocumentTrackingBook_ValidAuditUsers", "CreatedBy > 0 AND ModifiedBy > 0");
            });

            builder.HasKey(x => x.Id);

            // Basic Properties
            builder.Property(x => x.DocumentId)
                .IsRequired();

            builder.Property(x => x.TrackingBookId)
                .IsRequired();

            // Date Properties
            builder.Property(x => x.PublishDate)
                .IsRequired(false);

            builder.Property(x => x.ArriveDate)
                .IsRequired(false);

            // Number Properties
            builder.Property(x => x.NumberPage)
                .IsRequired(false);

            builder.Property(x => x.ArriveNumber)
                .IsRequired(false);

            // Text Properties
            builder.Property(x => x.Signer)
                .IsRequired(false)
                .HasMaxLength(255);
                
            builder.Property(x => x.ValueReferenceNumber)
                .IsRequired(false)
                .HasMaxLength(500);
                
            builder.Property(x => x.ReceiversInfor)
                .IsRequired(false)
                .HasColumnType("nvarchar(max)"); // JSON data can be large

            // Foreign Key Properties
            builder.Property(x => x.ReferenceTemplateId)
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
            builder.HasIndex(x => x.DocumentId);
            builder.HasIndex(x => x.TrackingBookId);
            builder.HasIndex(x => new { x.DocumentId, x.TrackingBookId })
                .IsUnique();
            builder.HasIndex(x => x.ReferenceTemplateId);
            builder.HasIndex(x => x.PublishDate);
            builder.HasIndex(x => x.ArriveDate);
            builder.HasIndex(x => x.ArriveNumber);
            builder.HasIndex(x => x.CreatedDate);
            builder.HasIndex(x => x.ModifiedDate);
            builder.HasIndex(x => x.CreatedBy);
            builder.HasIndex(x => x.ModifiedBy);
            builder.HasIndex(x => new { x.TrackingBookId, x.PublishDate });
            builder.HasIndex(x => new { x.TrackingBookId, x.ArriveDate });
            builder.HasIndex(x => new { x.DocumentId, x.PublishDate });
            builder.HasIndex(x => new { x.DocumentId, x.ArriveDate });

            // Relationships
            // 1. Document relationship (n-1: nhiều DocumentTrackingBook thuộc về 1 Document)
            builder.HasOne(x => x.Document)
                .WithMany(x => x.DocumentTrackingBooks)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. TrackingBook relationship (n-1: nhiều DocumentTrackingBook thuộc về 1 TrackingBook)
            builder.HasOne(x => x.TrackingBook)
                .WithMany(x => x.DocumentTrackingBooks)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. ReferenceTemplate relationship (n-1: nhiều DocumentTrackingBook có thể sử dụng 1 ReferenceTemplate)
            builder.HasOne(x => x.ReferenceTemplate)
                .WithMany(x => x.DocumentTrackingBooks)
                .HasForeignKey(x => x.ReferenceTemplateId)
                .OnDelete(DeleteBehavior.SetNull);


        }
    }
}
