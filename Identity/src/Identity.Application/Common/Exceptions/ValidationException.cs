namespace Identity.Application.Common.Exceptions;

public class ValidationException(string message) : AppException(message)
{
}