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
    internal sealed class DocumentSharedConfiguration : IEntityTypeConfiguration<DocumentShared>
    {
        public void Configure(EntityTypeBuilder<DocumentShared> builder)
        {
            builder.ToTable(TableNames.DocumentShareds);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.Purpose)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(x => x.IsViewable)
                .IsRequired();

            builder.Property(x => x.IsEditable)
                .IsRequired();

            builder.Property(x => x.IsDeletable)
                .IsRequired();

            builder.Property(x => x.Request)
                .HasColumnName("request")
                .HasMaxLength(1000);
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
            builder.HasIndex(x => x.CreatedDate);

            // Relationships
            builder.HasOne(x => x.Document)
                .WithMany(x => x.DocumentShared)
                .HasForeignKey(x => x.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.User)
                .WithMany(x => x.DocumentShared)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}

