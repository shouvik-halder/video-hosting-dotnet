using Identity.Application.Common.Exceptions;

namespace Identity.Host.Middlewares;
public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await HandleException(context, exception);
        }
    }

    private static async Task HandleException(
        HttpContext context,
        Exception exception)
    {
        context.Response.ContentType = "application/json";

        switch (exception)
        {
            case ConflictException conflict:
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                break;

            case UnAuthorizedException unauthorized:
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                break;

            case NotFoundExceptions notFound:
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                break;

            case ValidationException validation:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                break;

            case ArgumentException argument:
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                break;

            default:
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                break;
        }

        var response = new
        {
            message = exception.Message
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
