using MediatR;

namespace System.Domain.Application.CreditPayments.CreateCreditPayments
{
    public class CreateCreditPaymentsCommand : IRequest<CreateCreditPaymentsResult>
    {
        public long CustomerCreditId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Note { get; set; }
    }
}
