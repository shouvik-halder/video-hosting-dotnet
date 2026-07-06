using Project.Domain.Common;
using Project.Domain.Enums;

namespace Project.Domain.Aggregates.Project;

public sealed class ProjectMember : Entity<Guid>
{
    public Guid ProjectId { get; private set; }
    public Guid MemberId { get; private set; }
    public MemberRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }
    public DateTime? RemovedAt { get; private set; }

    private ProjectMember()
    {
    }

    private ProjectMember(
        Guid id,
        Guid projectId,
        Guid memberId,
        MemberRole role)
    {
        Id = id;
        ProjectId = projectId;
        MemberId = memberId;
        Role = role;
        JoinedAt = DateTime.UtcNow;
    }

    public static ProjectMember Create(
        Guid projectId,
        Guid memberId,
        MemberRole role)
    {
        return new ProjectMember(
            Guid.NewGuid(),
            projectId,
            memberId,
            role);
    }

    public void ChangeRole(MemberRole role)
    {
        if (RemovedAt.HasValue)
            throw new InvalidOperationException("Removed member cannot be modified.");

        Role = role;
    }

    public void Remove()
    {
        if (RemovedAt.HasValue)
            throw new InvalidOperationException("Member already removed.");

        RemovedAt = DateTime.UtcNow;
    }
}