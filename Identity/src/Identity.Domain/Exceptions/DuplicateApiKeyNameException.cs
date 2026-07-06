namespace Identity.Domain.Exceptions;

public sealed class DuplicateApiKeyNameException(string message = "Duplicate api key name") : Exception(message)
{
}