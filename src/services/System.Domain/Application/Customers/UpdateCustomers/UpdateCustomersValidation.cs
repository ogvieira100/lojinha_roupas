using FluentValidation;

namespace System.Domain.Application.Customers.UpdateCustomers
{
    public class UpdateCustomersValidation : AbstractValidator<UpdateCustomersCommand>
    {
        public UpdateCustomersValidation()
        {
            RuleFor(c => c.Name)
                .NotEmpty()
                .Length(3, 200)
                .WithMessage("Atenção Nome deve ter entre 3 e 200 caracteres");

            RuleFor(c => c.CPF)
                .NotEmpty()
                .Length(11, 14)
                .WithMessage("Atenção CPF deve ser válido");

            RuleFor(c => c.Phone)
                .NotEmpty()
                .Length(8, 20)
                .WithMessage("Atenção Telefone deve ser válido");

            RuleFor(c => c.Address)
                .NotEmpty()
                .Length(5, 300)
                .WithMessage("Atenção Endereço deve ter entre 5 e 300 caracteres");
        }
    }
}
