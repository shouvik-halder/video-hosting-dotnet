using Identity.Host.Mappings;
using Identity.Host.Requests.Authentication;
using Identity.Application.Features.Authentication.Register;

namespace Identity.API.Endpoints.Authentication;

public static class RegisterEndpoint
{
    public static IEndpointRouteBuilder MapRegisterEndpoint(
        this IEndpointRouteBuilder app)
    {
        app.MapPost(
            "/api/v1/auth/register",
            Register);

        return app;
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        RegisterCommandHandler handler,
        CancellationToken cancellationToken)
    {
        var command = request.ToCommand();

        var response = await handler.Handle(command, cancellationToken);

        return Results.Created($"/api/v1/users/{response.UserId}", response);
    }
}
