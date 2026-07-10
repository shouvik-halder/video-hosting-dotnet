using Project.Application.Features.Project.Create;
using Project.Host.Mappings;
using Project.Host.Requests.Project;

namespace Project.Host.Endpoints.Project;

public static class CreateEndpoint
{
    public static IEndpointRouteBuilder MapCreateEndPoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/project/create", Create);
        return app;
    }

    private static async Task<IResult> Create(
        CreateRequest request,
        HttpContext httpContext,
        CreateCommandHandler handler,
        CancellationToken cancellationToken)
    {
        if (!httpContext.Request.Headers.TryGetValue("X-User-Id", out var userIdHeader) ||
            !Guid.TryParse(userIdHeader, out var userId))
        {
            return Results.BadRequest("Missing or invalid X-User-Id header.");
        }

        var command = request.ToCommand();

        var response = await handler.Handle(command, userId, cancellationToken);

        return Results.Created($"/api/v1/projects/{response.ProjectId}", response);
    }
}