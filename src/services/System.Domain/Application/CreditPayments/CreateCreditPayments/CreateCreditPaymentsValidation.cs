using FluentValidation;

namespace System.Domain.Application.CreditPayments.CreateCreditPayments
{
    public class CreateCreditPaymentsValidation : AbstractValidator<CreateCreditPaymentsCommand>
    {
        public CreateCreditPaymentsValidation()
        {
            RuleFor(x => x.CustomerCreditId).GreaterThan(0);
            RuleFor(x => x.AmountPaid).GreaterThan(0);
            RuleFor(x => x.PaymentDate).NotEmpty();
            RuleFor(x => x.Note).MaximumLength(255).When(x => !string.IsNullOrEmpty(x.Note));
        }
    }
}
