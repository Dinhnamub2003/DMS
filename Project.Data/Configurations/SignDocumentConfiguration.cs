using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Abstractions.Entities;
using Project.Data.Constants;
using Project.Data.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Configurations
{
    internal sealed class SignDocumentConfiguration : IEntityTypeConfiguration<SignDocument>
    {
        public void Configure(EntityTypeBuilder<SignDocument> builder)
        {
            builder.ToTable(TableNames.SignDocuments);
            builder.HasKey(x => x.Id);
            // Properties
            builder.Property(x => x.DocumentId)
                .IsRequired();
            builder.Property(x => x.UserId)
                .IsRequired();
            // Relationships
            builder.HasOne(x => x.Document)
                .WithMany() 
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.User)
                .WithMany() 
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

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
        }
    }

}
