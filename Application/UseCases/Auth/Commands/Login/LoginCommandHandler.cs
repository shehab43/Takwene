using Application.Abstractions.Authentication;
using Domain.Abstractions.Contracts;
using Domain.Common;
using Domain.Entities.Users;
using MediatR;
using Microsoft.Extensions.Options;

namespace Application.UseCases.Auth.Commands.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LoginResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenProvider _tokenProvider;
    private readonly JwtOptions _jwtOptions;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenProvider tokenProvider,
        IOptions<JwtOptions> jwtOptions)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenProvider = tokenProvider;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<Result<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.LoginDto.Email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.LoginDto.Password, user.PasswordHash))
        {
            return Result.Failure<LoginResponse>(UserErrors.InvalidCredentials);
        }

        var accessToken = _tokenProvider.CreateAccessToken(user.Id, user.Email, user.Role.ToString());

        return Result.Success(new LoginResponse(
            accessToken,
            DateTime.UtcNow.AddMinutes(_jwtOptions.ExpirationMinutes),
            user.Id,
            user.Email,
            user.Role.ToString()));
    }
}
