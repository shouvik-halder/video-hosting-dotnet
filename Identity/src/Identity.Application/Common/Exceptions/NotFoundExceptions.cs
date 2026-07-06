namespace Identity.Application.Common.Exceptions;

public class NotFoundExceptions(string message) : AppException(message)
{
}