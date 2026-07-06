using Identity.Host.Mappings;
using Identity.Host.Requests.Authentication;
using Identity.Application.Features.Authentication.Login;

namespace Identity.API.Endpoints.Authentication;

public static class LoginEndpoint
{
    public static IEndpointRouteBuilder MapLoginEndpoint(
        this IEndpointRouteBuilder app)
    {
        app.MapPost(
            "/api/v1/auth/login",
            Login);

        return app;
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        LoginCommandHandler handler,
        CancellationToken cancellationToken)
    {
        var command = request.ToCommand();

        var response = await handler.Handle(command, cancellationToken);

        return Results.Ok(response);
    }
}
