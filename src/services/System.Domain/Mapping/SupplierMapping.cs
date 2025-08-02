using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models.Suppliers;
using Util.Data;

namespace System.Domain.Mapping
{
    public class SupplierMapping : BaseMapping<Supplier>
    {
        public override void Configure(EntityTypeBuilder<Supplier> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("Name");

            builder.Property(x => x.Document)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("Document");

            builder.Property(x => x.Phone)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("Phone");

            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("Email");

            builder.Property(x => x.Address)
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnName("Address");

            builder.ToTable("Suppliers");
        }

        public override TypeDatabase GetTypeDatabase()
            => TypeDatabase.Postgres;
    }
}
