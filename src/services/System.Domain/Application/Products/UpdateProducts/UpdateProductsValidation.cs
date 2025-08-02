using FluentValidation;

namespace System.Domain.Application.Products.UpdateProducts
{
    public class UpdateProductsValidation : AbstractValidator<UpdateProductsCommand>
    {
        public UpdateProductsValidation()
        {
            RuleFor(p => p.Name)
                .NotEmpty()
                .Length(3, 200)
                .WithMessage("Atenção Nome deve ter entre 3 e 200 caracteres");

            RuleFor(p => p.Barcode)
                .NotEmpty()
                .Length(5, 50)
                .WithMessage("Atenção Código de barras deve ser válido");

            RuleFor(p => p.Size)
                .NotEmpty()
                .Length(1, 20)
                .WithMessage("Atenção Tamanho deve ser válido");

            RuleFor(p => p.Color)
                .NotEmpty()
                .Length(1, 50)
                .WithMessage("Atenção Cor deve ser válida");

            RuleFor(p => p.Category)
                .NotEmpty()
                .Length(3, 100)
                .WithMessage("Atenção Categoria deve ter entre 3 e 100 caracteres");

            RuleFor(p => p.SalePrice)
                .GreaterThan(0)
                .WithMessage("Atenção Preço de venda deve ser maior que zero");

            RuleFor(p => p.CostPrice)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Atenção Preço de custo não pode ser negativo");

            RuleFor(p => p.SupplierId)
                .GreaterThan(0)
                .WithMessage("Atenção Fornecedor deve ser informado");
        }
    }
}
