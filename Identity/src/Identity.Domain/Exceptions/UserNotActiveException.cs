namespace Identity.Domain.Exceptions;

public sealed class UserNotActiveException(string message = "User is not active.") : Exception(message)
{
}