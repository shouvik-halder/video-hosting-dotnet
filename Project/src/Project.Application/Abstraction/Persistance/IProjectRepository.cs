using Project.Domain.ValueObjects;
using ProjectAggregate = Project.Domain.Aggregates.Project.Project;
namespace Project.Application.Abstraction.Persistance;


public interface IProjectRepository
{
    Task AddAsync(ProjectAggregate project, CancellationToken cancellationToken);

    Task<ProjectAggregate?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken);

    Task<ProjectAggregate?> GetByNameAsync(
        ProjectName name,
        Guid ownerId,
        CancellationToken cancellationToken);

    Task<bool> ExistsByNameAsync(
        ProjectName name,
        Guid ownerId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<ProjectAggregate>> GetByOwnerAsync(
        Guid ownerId,
        CancellationToken cancellationToken);

    // Task SaveChangesAsync(CancellationToken cancellationToken);
}