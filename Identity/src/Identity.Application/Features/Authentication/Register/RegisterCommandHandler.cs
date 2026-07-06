using Identity.Application.Abstraction.Persistence;
using Identity.Application.Abstraction.Security;
using Identity.Domain.Aggregates.User;
using Identity.Domain.ValueObjects;

namespace Identity.Application.Features.Authentication.Register;

public sealed class RegisterCommandHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }


    public async Task<RegisterResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        RegisterCommandValidator.Validate(command);

        var email = Email.Create(command.Email);

        var emailExists = await _userRepository.ExistsByEmailAsync(email, cancellationToken);

        if (emailExists)
        {
            throw new EmailAlreadyExistsException(command.Email);
        }

        var hashedPassword = _passwordHasher.Hash(command.Password);
        var passwordHash = PasswordHash.Create(hashedPassword);

        var firstName = PersonName.Create(command.FirstName);
        var lastName = PersonName.Create(command.LastName);

        var user = User.Create(email, passwordHash, firstName, lastName);

        await _userRepository.AddAsync(user, cancellationToken);

        return new RegisterResponse(user.Id, user.Email.ToString());
    }
}
