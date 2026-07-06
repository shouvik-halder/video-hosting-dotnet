using Identity.Application.Common.Exceptions;

namespace Identity.Application.Features.Authentication.Register;

public sealed class EmailAlreadyExistsException(string email) : ConflictException($"{email} already exists")
{
}