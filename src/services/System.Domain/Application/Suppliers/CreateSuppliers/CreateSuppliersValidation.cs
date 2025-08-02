using FluentValidation;

namespace System.Domain.Application.Suppliers.CreateSuppliers
{
    public class CreateSuppliersValidation : AbstractValidator<CreateSuppliersCommand>
    {
        public CreateSuppliersValidation()
        {
            RuleFor(s => s.Name)
                .NotEmpty()
                .Length(3, 200)
                .WithMessage("Atenção Nome deve ter entre 3 e 200 caracteres");

            RuleFor(s => s.Document)
                .NotEmpty()
                .Length(5, 20)
                .WithMessage("Atenção Documento deve ser válido");

            RuleFor(s => s.Phone)
                .NotEmpty()
                .Length(8, 20)
                .WithMessage("Atenção Telefone deve ser válido");

            RuleFor(s => s.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("Atenção Email deve ser válido");

            RuleFor(s => s.Address)
                .NotEmpty()
                .Length(5, 300)
                .WithMessage("Atenção Endereço deve ter entre 5 e 300 caracteres");
        }
    }
}
