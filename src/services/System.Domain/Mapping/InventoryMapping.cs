using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models.Inventory;
using Util.Data;

namespace System.Domain.Mapping
{
    public class InventoryMapping : BaseMapping<Inventory>
    {
        public override void Configure(EntityTypeBuilder<Inventory> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.ProductId)
                .IsRequired()
                .HasColumnName("ProductId");

            builder.Property(x => x.MovementType)
                .IsRequired()
                .HasColumnName("MovementType")
                .HasConversion<string>()
                .HasMaxLength(10);

            builder.Property(x => x.Quantity)
                .IsRequired()
                .HasColumnName("Quantity");

            builder.Property(x => x.MovementDate)
                .IsRequired()
                .HasColumnName("MovementDate");

            builder.Property(x => x.Note)
                .HasMaxLength(300)
                .HasColumnName("Note");

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId);

            builder.ToTable("Inventory");
        }

        public override TypeDatabase GetTypeDatabase()
            => TypeDatabase.Postgres;
    }
}
