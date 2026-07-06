using Identity.API.Endpoints.Authentication;

namespace Identity.Host.Extensions;

public static class EndpointExtensions
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(
        this IEndpointRouteBuilder app)
    {
        app.MapRegisterEndpoint();
        app.MapLoginEndpoint();

        // Later...
        // app.MapLogoutEndpoint();
        // app.MapRefreshTokenEndpoint();

        return app;
    }
}