using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using Project.Application.Abstraction.Persistance;
using Project.Domain.ValueObjects;

namespace Project.Infrastructure.Persistance.Repository;

public sealed class ProjectRepository : IProjectRepository
{
    private readonly ProjectDbContext _projectDbContext;
    public ProjectRepository(ProjectDbContext projectDbContext)
    {
        _projectDbContext = projectDbContext;
    }
    public async Task AddAsync(Domain.Aggregates.Project.Project project, CancellationToken cancellationToken)
    {
        await _projectDbContext.Projects.AddAsync(project, cancellationToken);
        await _projectDbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(ProjectName name, Guid ownerId, CancellationToken cancellationToken)
    {
        return await _projectDbContext.Projects.AnyAsync(x=>x.Name == name, cancellationToken);
    }

    public async Task<Domain.Aggregates.Project.Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken)
    {
        return await _projectDbContext.Projects.FirstOrDefaultAsync(x=>x.Id == projectId, cancellationToken);
    }

    public async Task<Domain.Aggregates.Project.Project?> GetByNameAsync(ProjectName name, Guid ownerId, CancellationToken cancellationToken)
    {
        return await _projectDbContext.Projects.FirstOrDefaultAsync(x=>x.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyList<Domain.Aggregates.Project.Project>> GetByOwnerAsync(Guid ownerId, CancellationToken cancellationToken)
    {
        return await _projectDbContext.Projects.Where(x=>x.OwnerId == ownerId).ToListAsync(cancellationToken);
    }
}