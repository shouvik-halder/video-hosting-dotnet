namespace Identity.Domain.Exceptions;

public sealed class InvalidApiKeyExpiryException(string message = "Invalid api key expiration") : Exception(message)
{
}