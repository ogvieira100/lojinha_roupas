using System;

namespace System.Domain.Models.CreditPayments
{
    public class CreditPayment : EntityBase
    {
        public long CustomerCreditId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Note { get; set; }
        public bool Active { get; set; } = true;

        // Navigation
        public virtual CustomerCredit CustomerCredit { get; set; }
    }
}
