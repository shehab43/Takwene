using Domain.Common;
using MediatR;

namespace Application.UseCases.Auth.Commands.Login;

public sealed record LoginCommand(LoginDto LoginDto) : IRequest<Result<LoginResponse>>;

public class LoginDto
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAt,
    Guid UserId,
    string Email,
    string Role);
