using FluentValidation;
using Siona.Auth.Models.DTOs;

namespace Siona.Auth.Validations
{
    public class LogoutDtoValidator : AbstractValidator<LogoutDto>
    {
        public LogoutDtoValidator()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0).WithMessage("El ID de sesión debe ser mayor que cero.");
        }
    }
}
