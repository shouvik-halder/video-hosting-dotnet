using Identity.Domain.Common;

namespace Identity.Domain.DomainEvents;

public sealed class UserRegisteredDomainEvent : DomainEvent
{
    public Guid UserId { get; }
    
    public UserRegisteredDomainEvent(Guid userId)
    {
        UserId = userId;
    }
}