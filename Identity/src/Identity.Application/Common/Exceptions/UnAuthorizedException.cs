namespace Identity.Application.Common.Exceptions;

public class UnAuthorizedException(string message) : AppException(message)
{
}