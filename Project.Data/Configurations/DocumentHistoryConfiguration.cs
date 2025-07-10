using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Constants;
using Project.Data.Entity;
using System.Text.Json;

namespace Project.Data.Configurations
{
    internal sealed class DocumentHistoryConfiguration : IEntityTypeConfiguration<DocumentHistory>
    {
        public void Configure(EntityTypeBuilder<DocumentHistory> builder)
        {
            builder.ToTable(TableNames.DocumentHistory);
            builder.HasKey(dh => dh.Id);

            builder.Property(dh => dh.ActionId)
                   .IsRequired();

            builder.Property(dh => dh.DocumentId)
                   .IsRequired();

            builder.Property(dh => dh.CreatedByName)
                   .HasMaxLength(255);

            // ✅ Sửa lỗi CS0854 tại đây
            builder.Property(dh => dh.ToSomebody)
                   .HasConversion(
                       v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                       v => DeserializeToSomebody(v)
                   )
                   .HasColumnType("NVARCHAR(MAX)");

            builder.HasOne(dh => dh.DocumentAction)
                   .WithMany()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(dh => dh.Document)
                   .WithMany(d => d.DocumentHistories)
                   .HasForeignKey(x => x.DocumentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }

        // ✅ Cần method này để tránh lỗi biểu thức lambda không hỗ trợ optional parameters
        private static List<string> DeserializeToSomebody(string json)
        {
            return JsonSerializer.Deserialize<List<string>>(json, new JsonSerializerOptions()) ?? new List<string>();
        }
    }
}
