using FluentValidation;

namespace System.Domain.Application.SaleItems.CreateSaleItems
{
    public class CreateSaleItemsValidation : AbstractValidator<CreateSaleItemsCommand>
    {
        public CreateSaleItemsValidation()
        {
            RuleFor(s => s.SaleId)
                .GreaterThan(0)
                .WithMessage("Atenção Venda deve ser informada");

            RuleFor(s => s.ProductId)
                .GreaterThan(0)
                .WithMessage("Atenção Produto deve ser informado");

            RuleFor(s => s.Quantity)
                .GreaterThan(0)
                .WithMessage("Atenção Quantidade deve ser maior que zero");

            RuleFor(s => s.UnitPrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Atenção Preço unitário não pode ser negativo");
        }
    }
}
