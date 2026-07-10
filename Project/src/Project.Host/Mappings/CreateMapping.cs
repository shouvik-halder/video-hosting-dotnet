using Project.Application.Features.Project.Create;
using Project.Host.Requests.Project;

namespace Project.Host.Mappings;

public static class CreateMapping
{
    public static CreateCommand ToCommand(this CreateRequest request)
    {
        return new CreateCommand(request.Name, request.Description);
    }
}