using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models.CustomerCredits;
using Util.Data;

namespace System.Domain.Mapping
{
    public class CustomerCreditMapping : BaseMapping<CustomerCredit>
    {
        public override void Configure(EntityTypeBuilder<CustomerCredit> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId");

            builder.Property(x => x.SaleId)
                .IsRequired()
                .HasColumnName("SaleId");

            builder.Property(x => x.CreditAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("CreditAmount");

            builder.Property(x => x.OutstandingBalance)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("OutstandingBalance");

            builder.Property(x => x.CreditDate)
                .IsRequired()
                .HasColumnName("CreditDate");

            builder.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId);

            builder.HasOne(x => x.Sale)
                .WithMany()
                .HasForeignKey(x => x.SaleId);

            builder.ToTable("CustomerCredits");
        }

        public override TypeDatabase GetTypeDatabase()
            => TypeDatabase.Postgres;
    }
}
