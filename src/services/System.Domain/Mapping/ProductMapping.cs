using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models.Products;
using Util.Data;

namespace System.Domain.Mapping
{
    public class ProductMapping : BaseMapping<Product>
    {
        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("Name");

            builder.Property(x => x.Barcode)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("Barcode");

            builder.HasIndex(x => x.Barcode).IsUnique();

            builder.Property(x => x.Size)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("Size");

            builder.Property(x => x.Color)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("Color");

            builder.Property(x => x.Category)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("Category");

            builder.Property(x => x.SalePrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("SalePrice");

            builder.Property(x => x.CostPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)")
                .HasColumnName("CostPrice");

            builder.Property(x => x.SupplierId)
                .IsRequired()
                .HasColumnName("SupplierId");

            builder.Property(x => x.IsActive)
                .IsRequired()
                .HasColumnName("IsActive");

            builder.HasOne(x => x.Supplier)
                .WithMany()
                .HasForeignKey(x => x.SupplierId);

            builder.ToTable("Products");
        }

        public override TypeDatabase GetTypeDatabase()
            => TypeDatabase.Postgres;
    }
}
