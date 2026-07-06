using Identity.Domain.Common;
using Identity.Domain.DomainEvents;
using Identity.Domain.Enums;
using Identity.Domain.Exceptions;
using Identity.Domain.ValueObjects;

namespace Identity.Domain.Aggregates.User;

public sealed class User : AggregateRoot
{
    // private readonly List<ApiKey> _apiKeys = [];
    // public IReadOnlyCollection<ApiKey> ApiKeys => _apiKeys.AsReadOnly();
    public Email Email { get; private set; }
    public PasswordHash PasswordHash { get; private set; }
    public PersonName FirstName { get; private set; }
    public PersonName LastName { get; private set; }
    public UserStatus Status { get; private set; }

    private User(Guid id, Email email, PasswordHash passwordHash, PersonName firstName, PersonName lastName) : base(id)
    {
        Email = email;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        Status = UserStatus.Active;
    }

    public static User Create(Email email, PasswordHash passwordHash, PersonName firstName, PersonName lastName)
    {
        var user =  new User(Guid.NewGuid(), email, passwordHash, firstName, lastName);
        user.AddDomainEvent(new UserRegisteredDomainEvent(user.Id));
        return user;
    }

    // public ApiKey GenerateApiKey(ApiKeyIdentifier apiKeyId, ApiKeySecretHash secretHash, ApiKeyName name, DateTime expiresAt, int maximumAllowedKeys)
    // {
    //     if (Status != UserStatus.Active)
    //         throw new UserNotActiveException();

    //     if (_apiKeys.Count(k => k.IsValid()) >= maximumAllowedKeys)
    //         throw new MaximumApiKeysReachedException();

    //     if (_apiKeys.Any(k => k.Name == name && k.IsValid()))
    //         throw new DuplicateApiKeyNameException();

    //     if (expiresAt <= DateTime.UtcNow)
    //         throw new InvalidApiKeyExpiryException();

    //     var apiKey = new ApiKey(
    //         Guid.NewGuid(),
    //         apiKeyId,
    //         secretHash,
    //         name,
    //         expiresAt);

    //     _apiKeys.Add(apiKey);

    //     AddDomainEvent(new ApiKeyGeneratedDomainEvent(Id, apiKey.Id));

    //     return apiKey;
    // }
}