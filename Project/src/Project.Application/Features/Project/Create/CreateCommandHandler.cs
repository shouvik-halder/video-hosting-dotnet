
using Project.Application.Abstraction.Persistance;
using Project.Domain.ValueObjects;
using ProjectAggregate = Project.Domain.Aggregates.Project.Project;


namespace Project.Application.Features.Project.Create;

public sealed class CreateCommandHandler
{
    IProjectRepository _projectRepository;
    public CreateCommandHandler(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<CreateResponse> Handle(CreateCommand command, Guid ownerId, CancellationToken cancellationToken)
    {
        var name = ProjectName.Create(command.Name);
        var description = ProjectDescription.Create(command.Description);

        var exists = await _projectRepository.ExistsByNameAsync(name, ownerId, cancellationToken);

        if (exists)
        {
            throw new Exception($"Project with name {name.Value} already exists");
        }

        var project = ProjectAggregate.Create(name, description, ownerId);

        await _projectRepository.AddAsync(project, cancellationToken);
        return new CreateResponse(project.Id, project.Name.ToString());
    }
}