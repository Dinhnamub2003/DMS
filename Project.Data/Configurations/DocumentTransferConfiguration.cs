using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Configurations
{
    internal sealed class DocumentTransferConfiguration : IEntityTypeConfiguration<DocumentTransfer>
    {
           public void Configure(EntityTypeBuilder<DocumentTransfer> builder)
        {
            builder.ToTable(TableNames.DocumentTransfers);

            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Status)
               .HasConversion<int>()
               .IsRequired();

            builder.Property(x => x.DocumentId)
             .IsRequired();

            builder.Property(x => x.UserIds)
             .HasConversion<string>();

            builder.Property(x => x.DepartmentIds)
            .HasConversion<string>();

            builder.Property(x => x.OrganizationId)
                .IsRequired();
            builder.Property(x => x.OrganizationSenderId)
            .IsRequired();

            builder.Property(x => x.SymbolNumber)
                .IsRequired(false)
                .HasMaxLength(100);

            builder.Property(x => x.Signer)
                .IsRequired(false)
                .HasMaxLength(200);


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
            builder.HasIndex(x => x.OrganizationId);
            builder.HasIndex(x => x.OrganizationSenderId);
            builder.HasIndex(x => x.Status);

            // Relationships
            builder.HasMany(x => x.Documents)
                .WithOne(x => x.DocumentTransfer)
                .HasForeignKey(x => x.DocumentTransferId)
                .OnDelete(DeleteBehavior.SetNull);


            
        }
    }
}
