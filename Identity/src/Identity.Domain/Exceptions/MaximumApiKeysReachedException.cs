namespace Identity.Domain.Exceptions;

public sealed class MaximumApiKeysReachedException(string message = "Maximum api keys reached") : Exception(message)
{
}