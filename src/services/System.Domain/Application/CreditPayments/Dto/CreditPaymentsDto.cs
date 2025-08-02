namespace System.Domain.Application.CreditPayments.Dto
{
    public class CreditPaymentsDto
    {
        public long Id { get; set; }
        public long CustomerCreditId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Note { get; set; }
        public bool Active { get; set; }
    }
}
