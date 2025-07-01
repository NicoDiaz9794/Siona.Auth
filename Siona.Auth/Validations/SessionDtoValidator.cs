using FluentValidation;
using Siona.Auth.Models.DTOs;

namespace Siona.Auth.Validations
{
    public class SessionDtoValidator : AbstractValidator<SessionDto>
    {
        public SessionDtoValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("El ID de usuario debe ser mayor que cero.");

            RuleFor(x => x.SessionToken)
                .NotEmpty().WithMessage("El token de sesión es obligatorio.")
                .MaximumLength(255);

            RuleFor(x => x.SessionIp)
                .MaximumLength(45);

            RuleFor(x => x.SessionDeviceInfo)
                .MaximumLength(45);
        }
    }
}
