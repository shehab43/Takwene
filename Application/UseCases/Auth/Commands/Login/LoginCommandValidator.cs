using Domain.Entities.Users;
using FluentValidation;

namespace Application.UseCases.Auth.Commands.Login;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.LoginDto.Email)
            .NotEmpty()
            .WithMessage(UserErrors.EmailRequired.Description)
            .WithErrorCode(UserErrors.EmailRequired.Code)
            .EmailAddress()
            .WithMessage(UserErrors.EmailInvalid.Description)
            .WithErrorCode(UserErrors.EmailInvalid.Code);

        RuleFor(x => x.LoginDto.Password)
            .NotEmpty()
            .WithMessage(UserErrors.PasswordRequired.Description)
            .WithErrorCode(UserErrors.PasswordRequired.Code);
    }
}
