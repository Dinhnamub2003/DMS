using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Project.Data.Entity;
using Project.Data.Constants;

namespace Project.Data.Configurations
{
    internal sealed class EmailRequestQueueConfiguration : IEntityTypeConfiguration<EmailRequestQueue>
    {
        public void Configure(EntityTypeBuilder<EmailRequestQueue> builder)
        {
            builder.ToTable(TableNames.EmailRequestQueues); // Assuming you add this to TableNames

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Subject)
                .HasMaxLength(255);

            builder.Property(x => x.MsgBody)
                .IsRequired();

            builder.Property(x => x.ToList)
                .IsRequired();

            builder.Property(x => x.CcList)
                .HasMaxLength(255);

            builder.Property(x => x.BccList)
                .HasMaxLength(255);

            builder.Property(x => x.RequestTime)
                .IsRequired();

            builder.Property(x => x.SentTime);

            builder.Property(x => x.IsHtml)
                .IsRequired();

            builder.Property(x => x.Retry)
                .HasDefaultValue(false);

            builder.Property(x => x.NumberOfTimeRetried)
                .HasDefaultValue(0);

            builder.Property(x => x.Status)
                .HasConversion<string>() // Store enum as string
                .IsRequired();

            builder.Property(x => x.ExpectedSendTime);

            builder.Property(x => x.AttachmentsJson);
            

            // Indexes (optional, but good for performance)
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.RequestTime);
        }
    }
}