using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;

namespace Project.Data.Configurations
{
    internal sealed class ComponentReferenceTemplateConfiguration : IEntityTypeConfiguration<ComponentReferenceTemplate>
    {
        public void Configure(EntityTypeBuilder<ComponentReferenceTemplate> builder)
        {
            builder.ToTable(TableNames.ComponentReferenceTemplate);

            builder.HasKey(x => x.Id);

            // Foreign Keys
            builder.Property(x => x.Element)
                .IsRequired();

            builder.Property(x => x.Acronym)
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
        }
    }
}
