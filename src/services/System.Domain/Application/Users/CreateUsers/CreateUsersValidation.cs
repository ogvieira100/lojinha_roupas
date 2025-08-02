using FluentValidation;

namespace System.Domain.Application.Users.CreateUsers
{
    public class CreateUsersValidation : AbstractValidator<CreateUsersCommand>
    {
        public CreateUsersValidation()
        {
            RuleFor(pr => pr.Email)
              .NotEmpty()
              .EmailAddress()
              .WithMessage("Atenção o e-mail deve ser um e-mail válido");

            RuleFor(pr => pr.UserName)
                .NotEmpty()
                .Length(3, 256)
                .WithMessage("Atenção UserName tem estar entre 3 e 256");

            RuleFor(pr => pr.Name)
               .NotEmpty()
               .Length(3, 100)
               .WithMessage("Atenção Nome tem estar entre 3 e 100");

            RuleFor(pr => pr.Password)
                .NotEmpty()
                .Length(6, 20)
                .WithMessage("Atenção a senha deve ter entre 6 e 20 caracteres");

            RuleFor(pr => pr.ConfirmPassword)
                .NotEmpty()
                .Equal(pr => pr.Password)
                .WithMessage("Atenção a senha e a confirmação de senha não são iguais");

            RuleFor(pr => pr.BirthDate)
                .NotEmpty()
                .Must(pr => pr < DateTime.Now.AddYears(-18))
                .WithMessage("Atenção a data de nascimento deve ser maior que 18 anos");
        }

    }
}
