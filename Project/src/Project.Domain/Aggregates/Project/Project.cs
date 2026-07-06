using Project.Domain.Common;
using Project.Domain.DomainEvents;
using Project.Domain.Enums;
using Project.Domain.ValueObjects;

namespace Project.Domain.Aggregates.Project;

public sealed class Project : AggregateRoot
{
    private readonly List<ProjectMember> _projectMembers = [];

    public ProjectName Name { get; private set; } = null!;
    public ProjectDescription Description { get; private set; } = null!;
    public Guid OwnerId { get; private set; }
    public ProjectStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    public IReadOnlyCollection<ProjectMember> ProjectMembers =>
        _projectMembers.AsReadOnly();

    private Project()
    {
    }

    private Project(
        Guid id,
        ProjectName name,
        ProjectDescription description,
        Guid ownerId)
    {
        Id = id;
        Name = name;
        Description = description;
        OwnerId = ownerId;
        Status = ProjectStatus.Active;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Project Create(
        ProjectName name,
        ProjectDescription description,
        Guid ownerId)
    {
        var project = new Project(
            Guid.NewGuid(),
            name,
            description,
            ownerId);

        project._projectMembers.Add(
            ProjectMember.Create(
                project.Id,
                ownerId,
                MemberRole.Owner));

        project.AddDomainEvent(
            new ProjectCreatedDomainEvent(project.Id));

        return project;
    }

    public void Rename(ProjectName name)
    {
        ThrowIfDeleted();

        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddMember(Guid memberId, MemberRole role)
    {
        ThrowIfDeleted();

        if (_projectMembers.Any(x =>
                x.MemberId == memberId &&
                x.RemovedAt == null))
        {
            throw new InvalidOperationException("Member already exists.");
        }

        _projectMembers.Add(
            ProjectMember.Create(
                Id,
                memberId,
                role));

        UpdatedAt = DateTime.UtcNow;

        // AddDomainEvent(new MemberAddedDomainEvent(Id, memberId));
    }

    public void RemoveMember(Guid memberId)
    {
        ThrowIfDeleted();

        if (memberId == OwnerId)
            throw new InvalidOperationException("Owner cannot be removed.");

        var member = _projectMembers.FirstOrDefault(x =>
            x.MemberId == memberId &&
            x.RemovedAt == null) ?? throw new InvalidOperationException("Member not found.");
        member.Remove();

        UpdatedAt = DateTime.UtcNow;

        // AddDomainEvent(new MemberRemovedDomainEvent(Id, memberId));
    }

    public void ChangeRole(Guid memberId, MemberRole role)
    {
        ThrowIfDeleted();

        var member = _projectMembers.FirstOrDefault(x =>
            x.MemberId == memberId &&
            x.RemovedAt == null);

        if (member is null)
            throw new InvalidOperationException("Member not found.");

        member.ChangeRole(role);

        UpdatedAt = DateTime.UtcNow;
    }

    public void TransferOwnership(Guid newOwnerId)
    {
        ThrowIfDeleted();

        if (newOwnerId == OwnerId)
            return;

        var currentOwner = _projectMembers.FirstOrDefault(x =>
            x.MemberId == OwnerId &&
            x.RemovedAt == null) ?? throw new InvalidOperationException("Current owner must be an active member.");

        var newOwner = _projectMembers.FirstOrDefault(x =>
            x.MemberId == newOwnerId &&
            x.RemovedAt == null);

        if (newOwner is null)
            throw new InvalidOperationException("New owner must be a member.");

        currentOwner.ChangeRole(MemberRole.Admin);
        newOwner.ChangeRole(MemberRole.Owner);

        OwnerId = newOwnerId;
        UpdatedAt = DateTime.UtcNow;

        // AddDomainEvent(new OwnershipTransferredDomainEvent(Id, newOwnerId));
    }

    public void Delete()
    {
        ThrowIfDeleted();

        Status = ProjectStatus.Deleted;
        DeletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        // AddDomainEvent(new ProjectDeletedDomainEvent(Id));
    }

    private void ThrowIfDeleted()
    {
        if (Status == ProjectStatus.Deleted)
            throw new InvalidOperationException("Project has been deleted.");
    }
}
