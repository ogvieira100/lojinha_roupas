using FluentValidation;

namespace System.Domain.Application.Sales.UpdateSales
{
    public class UpdateSalesValidation : AbstractValidator<UpdateSalesCommand>
    {
        public UpdateSalesValidation()
        {
            RuleFor(s => s.CustomerId)
                .GreaterThan(0)
                .WithMessage("Atenção Cliente deve ser informado");

            RuleFor(s => s.TotalAmount)
                .GreaterThan(0)
                .WithMessage("Atenção Valor total deve ser maior que zero");

            RuleFor(s => s.PaymentType)
                .NotEmpty()
                .MaximumLength(50)
                .WithMessage("Atenção Tipo de pagamento deve ser informado e ter até 50 caracteres");
        }
    }
}
