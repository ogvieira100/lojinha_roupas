using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models;
using Util.Data;

namespace System.Domain.Mapping
{
    public class CustomerMapping : BaseMapping<Customer>
    {
        public override void Configure(EntityTypeBuilder<Customer> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnName("Name");

            builder.Property(x => x.CPF)
                .IsRequired()
                .HasMaxLength(14)
                .HasColumnName("CPF");

            builder.Property(x => x.Phone)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnName("Phone");

            builder.Property(x => x.Address)
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnName("Address");

            builder.Property(x => x.CanUseCredit)
                .IsRequired()
                .HasColumnName("CanUseCredit");

            builder.ToTable("Customers");
        }

        public override TypeDatabase GetTypeDatabase()
            => TypeDatabase.Postgres;
    }
}
