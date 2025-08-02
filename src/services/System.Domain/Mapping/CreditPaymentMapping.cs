using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Domain.Models.CreditPayments;

namespace System.Domain.Mapping
{
    public class CreditPaymentMapping : IEntityTypeConfiguration<CreditPayment>
    {
        public void Configure(EntityTypeBuilder<CreditPayment> builder)
        {
            builder.ToTable("CreditPayments");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AmountPaid).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.PaymentDate).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(255);
            builder.Property(x => x.Active).IsRequired();

            builder.HasOne(x => x.CustomerCredit)
                .WithMany()
                .HasForeignKey(x => x.CustomerCreditId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
