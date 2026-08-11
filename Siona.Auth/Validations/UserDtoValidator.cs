using FluentValidation;
using Siona.Auth.Models.DTOs;

namespace Siona.Auth.Validations
{
    public class UserDtoValidator : AbstractValidator<UserDto>
    {
        public UserDtoValidator()
        {
            RuleFor(x => x.AzureId)
                .NotEmpty().WithMessage("AzureId es obligatorio.")
                .MaximumLength(250);

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(125);

            RuleFor(x => x.UserSurname)
                .NotEmpty().WithMessage("El apellido es obligatorio.")
                .MaximumLength(125);

            RuleFor(x => x.UserEmail)
                .NotEmpty().WithMessage("El correo es obligatorio.")
                .EmailAddress().WithMessage("Formato de correo inválido.")
                .MaximumLength(250);

            RuleFor(x => x.UserJobTitle)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.UserJobTitle));

            RuleFor(x => x.UserDepartment)
                .MaximumLength(100).When(x => !string.IsNullOrEmpty(x.UserDepartment));
        }
    }
}
