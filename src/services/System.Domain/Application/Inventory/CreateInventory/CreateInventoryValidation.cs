using FluentValidation;
using System.Domain.Models.Inventory;

namespace System.Domain.Application.Inventory.CreateInventory
{
    public class CreateInventoryValidation : AbstractValidator<CreateInventoryCommand>
    {
        public CreateInventoryValidation()
        {
            RuleFor(i => i.ProductId)
                .GreaterThan(0)
                .WithMessage("Atenção Produto deve ser informado");

            RuleFor(i => i.MovementType)
                .IsInEnum()
                .WithMessage("Atenção Tipo de movimento inválido");

            RuleFor(i => i.Quantity)
                .GreaterThan(0)
                .WithMessage("Atenção Quantidade deve ser maior que zero");

            RuleFor(i => i.Note)
                .MaximumLength(300)
                .WithMessage("Atenção Observação deve ter até 300 caracteres");
        }
    }
}
