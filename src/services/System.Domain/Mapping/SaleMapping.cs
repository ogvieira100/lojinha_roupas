using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models.Sales;
using Util.Data;

namespace System.Domain.Mapping
{
    public class SaleMapping : BaseMapping<Sale>
    {
        public override void Configure(EntityTypeBuilder<Sale> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.CustomerId)
                .IsRequired()
                .HasColumnName("CustomerId");

            builder.Property(x => x.SaleDate)
                .IsRequired()
                .HasColumnName("SaleDate");

            builder.Property(x => x.TotalAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("TotalAmount");

            builder.Property(x => x.IsPaid)
                .IsRequired()
                .HasColumnName("IsPaid");

            builder.Property(x => x.PaymentType)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("PaymentType");

            builder.HasOne(x => x.Customer)
                .WithMany()
                .HasForeignKey(x => x.CustomerId);

            builder.ToTable("Sales");
        }

        public override TypeDatabase GetTypeDatabase()
            => TypeDatabase.Postgres;
    }
}
