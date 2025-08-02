using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models.SaleItems;
using Util.Data;

namespace System.Domain.Mapping
{
    public class SaleItemMapping : BaseMapping<SaleItem>
    {
        public override void Configure(EntityTypeBuilder<SaleItem> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.SaleId)
                .IsRequired()
                .HasColumnName("SaleId");

            builder.Property(x => x.ProductId)
                .IsRequired()
                .HasColumnName("ProductId");

            builder.Property(x => x.Quantity)
                .IsRequired()
                .HasColumnName("Quantity");

            builder.Property(x => x.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("UnitPrice");

            builder.HasOne(x => x.Sale)
                .WithMany()
                .HasForeignKey(x => x.SaleId);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId);

            builder.ToTable("SaleItems");
        }

        public override TypeDatabase GetTypeDatabase()
            => TypeDatabase.Postgres;
    }
}
