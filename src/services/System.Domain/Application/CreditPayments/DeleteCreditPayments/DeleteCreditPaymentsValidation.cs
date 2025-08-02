using FluentValidation;

namespace System.Domain.Application.CreditPayments.DeleteCreditPayments
{
    public class DeleteCreditPaymentsValidation : AbstractValidator<DeleteCreditPaymentsCommand>
    {
        public DeleteCreditPaymentsValidation()
        {
            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}
