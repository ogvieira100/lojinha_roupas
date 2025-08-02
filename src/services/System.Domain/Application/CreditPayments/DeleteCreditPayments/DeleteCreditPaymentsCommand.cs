using MediatR;

namespace System.Domain.Application.CreditPayments.DeleteCreditPayments
{
    public class DeleteCreditPaymentsCommand : IRequest<DeleteCreditPaymentsResult>
    {
        public long Id { get; set; }
    }
}
