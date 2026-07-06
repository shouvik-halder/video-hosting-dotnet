using Identity.Application.Common.Exceptions;

namespace Identity.Application.Features.Authentication.Login;

public static class LoginCommandValidator
{
    public static void Validate(LoginCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
            throw new ValidationException("Email is required.");

        if (!command.Email.Contains('@'))
            throw new ValidationException("Email is invalid.");

        if (string.IsNullOrWhiteSpace(command.Password))
            throw new ValidationException("Password is required.");
    }
}
