using Microsoft.EntityFrameworkCore;
using Project.Domain.Aggregates.Project;
using ProjectAggregate = Project.Domain.Aggregates.Project.Project;


namespace Project.Infrastructure.Persistance;

public sealed class ProjectDbContext:DbContext
{
    public ProjectDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
    {
        
    }

    public DbSet<ProjectAggregate> Projects => Set<ProjectAggregate>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProjectDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}