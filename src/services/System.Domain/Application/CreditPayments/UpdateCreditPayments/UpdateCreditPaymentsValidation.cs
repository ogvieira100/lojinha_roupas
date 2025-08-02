using FluentValidation;

namespace System.Domain.Application.CreditPayments.UpdateCreditPayments
{
    public class UpdateCreditPaymentsValidation : AbstractValidator<UpdateCreditPaymentsCommand>
    {
        public UpdateCreditPaymentsValidation()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.CustomerCreditId).GreaterThan(0);
            RuleFor(x => x.AmountPaid).GreaterThan(0);
            RuleFor(x => x.PaymentDate).NotEmpty();
            RuleFor(x => x.Note).MaximumLength(255).When(x => !string.IsNullOrEmpty(x.Note));
        }
    }
}
