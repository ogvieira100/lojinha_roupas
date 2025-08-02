using MediatR;

namespace System.Domain.Application.CreditPayments.UpdateCreditPayments
{
    public class UpdateCreditPaymentsCommand : IRequest<UpdateCreditPaymentsResult>
    {
        public long Id { get; set; }
        public long CustomerCreditId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? Note { get; set; }
    }
}
