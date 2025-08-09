using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.ToTable(TableNames.Documents);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Summary)
                .IsRequired();
            builder.Property(x => x.ProcessingContent)
               .IsRequired(false);


            // Properties
            builder.Property(x => x.SymbolNumber)
                .IsRequired();


            builder.Property(x => x.ProcessingContent)
               .IsRequired(false);



            builder.Property(x => x.Urgency)
                .HasConversion<int>()
                .IsRequired();


            builder.Property(x => x.Security)
                .HasConversion<int>()
                .IsRequired();


            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Location)
              .HasConversion<int>()
              .IsRequired();


            

            builder.Property(x => x.Type)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.ProcessingEndDate)
                .IsRequired(false);

            builder.Property(x => x.WorkflowId)
                  .IsRequired();



            // Foreign Keys
            builder.Property(x => x.CategoryId)
                .IsRequired();

            builder.Property(x => x.DeptId)
                .IsRequired();

            builder.Property(x => x.OrganizationId)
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
            builder.HasIndex(x => new { x.CategoryId, x.Type });
            builder.HasIndex(x => x.DeptId);
            builder.HasIndex(x => x.OrganizationId);
            builder.HasIndex(x => x.CreatedDate);
            builder.HasIndex(x => x.ProcessingEndDate);

            // Relationships
            builder.HasOne(x => x.Category)
                .WithMany(x => x.Documents)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Department)
                .WithMany(x => x.Documents)
                .HasForeignKey(x => x.DeptId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Organization)
                .WithMany(x => x.Documents)
                .HasForeignKey(x => x.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(x => x.FileUploads)
                .WithOne(x => x.Document)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasMany(x => x.DocumentFeedbacks)
                .WithOne(x => x.Document)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.DocumentHistories)
                .WithOne(x => x.Document)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.TrackingBook)
                .WithMany(x => x.Documents)
                .HasForeignKey(x => x.TrackingBookId)
                .OnDelete(DeleteBehavior.Cascade); 


        }
    }
}
