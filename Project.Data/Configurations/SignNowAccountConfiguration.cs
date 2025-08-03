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
    internal sealed class SignNowAccountConfiguration : IEntityTypeConfiguration<SignNowAccount>
    {
        public void Configure(EntityTypeBuilder<SignNowAccount> builder)
        {
            builder.ToTable(TableNames.SignNowAccounts);
            builder.HasKey(x => x.Id);
            // Properties

            builder.Property(x => x.AuthorizationCode)
                .HasMaxLength(250)
                .IsRequired();
            builder.Property(x => x.OrganizationId)
                .IsRequired();

            builder.Property(x => x.UserName)
                .HasMaxLength(250)
                .IsRequired();

            builder.Property(x => x.Password)
                       .HasMaxLength(250)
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
