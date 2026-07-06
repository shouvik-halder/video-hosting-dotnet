using Identity.Domain.Common;

namespace Identity.Domain.DomainEvents;

public sealed class ApiKeyGeneratedDomainEvent : DomainEvent
{
    public Guid UserId { get; }

    public Guid ApiKeyId { get; }

    public ApiKeyGeneratedDomainEvent(Guid userId, Guid apiKeyId)
    {
        UserId = userId;
        ApiKeyId = apiKeyId;
    }
}