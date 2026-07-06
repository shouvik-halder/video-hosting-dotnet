using Identity.Application.Common.Exceptions;

namespace Identity.Application.Features.Authentication.Register;

public static class RegisterCommandValidator
{
    public static void Validate(RegisterCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.FirstName))
            throw new ValidationException("First name is required.");

        if (string.IsNullOrWhiteSpace(command.LastName))
            throw new ValidationException("Last name is required.");

        if (string.IsNullOrWhiteSpace(command.Email))
            throw new ValidationException("Email is required.");

        if (!command.Email.Contains('@'))
            throw new ValidationException("Email is invalid.");

        if (string.IsNullOrWhiteSpace(command.Password))
            throw new ValidationException("Password is required.");

        if (command.Password.Length < 8)
            throw new ValidationException("Password must be at least 8 characters.");
    }
}
