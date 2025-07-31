using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class DocumentProcessConfiguration : IEntityTypeConfiguration<DocumentProcess>
    {
        public void Configure(EntityTypeBuilder<DocumentProcess> builder)
        {
            builder.ToTable(TableNames.DocumentProcess);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Status)
               .HasConversion<string>()
               .HasMaxLength(50)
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

        
            builder.HasIndex(x => x.CreatedDate);


            builder.HasOne(x => x.DocumentShare)
             .WithMany(x => x.DocumentProcesses)
             .HasForeignKey(x => x.DocumentShareId)
             .OnDelete(DeleteBehavior.Cascade);


            builder.HasOne(x => x.User)
             .WithMany(x => x.DocumentProcesses)
             .HasForeignKey(x => x.CreatedBy)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
