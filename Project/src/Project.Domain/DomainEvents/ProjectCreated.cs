using Project.Domain.Common;

namespace Project.Domain.DomainEvents;

public sealed class ProjectCreatedDomainEvent : DomainEvent
{
    public Guid ProjectId{get; private set;}
    public ProjectCreatedDomainEvent(Guid projectId)
    {
        ProjectId = projectId;
    } 
}