using Identity.Application.Abstraction.Persistence;
using Identity.Application.Abstraction.Security;
using Identity.Application.Common.Exceptions;
using Identity.Domain.ValueObjects;

namespace Identity.Application.Features.Authentication.Login;

public sealed class LoginCommandHandler
{
    private readonly IJwtProvider _jwtProvider;
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    public LoginCommandHandler(IJwtProvider jwtProvider, IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _jwtProvider = jwtProvider;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }


    public async Task<LoginResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        LoginCommandValidator.Validate(command);

        var email = Email.Create(command.Email);

        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (user == null)
        {
            throw new UnAuthorizedException("Invalid email or password.");
        }

        var isPasswordVerified = _passwordHasher.Verify(command.Password, user.PasswordHash.ToString());
        if (!isPasswordVerified)
        {
            throw new UnAuthorizedException("Invalid email or password.");
        }

        var token = _jwtProvider.Generate(user);
        return new LoginResponse(user.Id, token);

    }
}
