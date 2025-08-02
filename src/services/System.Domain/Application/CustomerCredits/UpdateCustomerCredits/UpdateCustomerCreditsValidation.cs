using FluentValidation;

namespace System.Domain.Application.CustomerCredits.UpdateCustomerCredits
{
    public class UpdateCustomerCreditsValidation : AbstractValidator<UpdateCustomerCreditsCommand>
    {
        public UpdateCustomerCreditsValidation()
        {
            RuleFor(c => c.CustomerId)
                .GreaterThan(0)
                .WithMessage("Atenção Cliente deve ser informado");

            RuleFor(c => c.SaleId)
                .GreaterThan(0)
                .WithMessage("Atenção Venda deve ser informada");

            RuleFor(c => c.CreditAmount)
                .GreaterThan(0)
                .WithMessage("Atenção Valor do crédito deve ser maior que zero");

            RuleFor(c => c.OutstandingBalance)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Atenção Saldo devedor não pode ser negativo");
        }
    }
}
