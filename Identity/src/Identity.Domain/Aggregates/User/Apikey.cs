// using Identity.Domain.Common;
// using Identity.Domain.ValueObjects;
// using Microsoft.AspNetCore.Routing.Constraints;

// namespace Identity.Domain.Aggregates.User;

// public sealed class ApiKey : Entity<Guid>
// {
//     public ApiKeyIdentifier ApiKeyId { get; private set; }
//     public ApiKeySecretHash SecretHash { get; private set; }
//     public ApiKeyName Name { get; private set; }
//     public DateTime CreatedAt { get; private set; }
//     public DateTime ExpiresAt { get; private set; }
//     public DateTime? LastUsedAt { get; private set; }
//     public DateTime? RevokedAt { get; private set; }

//     private ApiKey()
//     {
//     }

//     internal ApiKey(Guid id, ApiKeyIdentifier apiKeyId, ApiKeySecretHash secretHash, ApiKeyName name, DateTime expiresAt) : base(id)
//     {
//         ApiKeyId = apiKeyId;
//         SecretHash = secretHash;
//         Name = name;
//         ExpiresAt = expiresAt;
//         CreatedAt = DateTime.UtcNow;
//     }

//     // public static ApiKey Create(string apiKeyId, string apiKeySecretHash, string name, DateTime expiresAt)
//     // {
//     //     return new ApiKey(Guid.NewGuid(), apiKeyId, apiKeySecretHash, name, expiresAt);
//     // }

//     public void Revoke()
//     {
//         if(IsRevoked()) return;
//         RevokedAt = DateTime.UtcNow;
//     }
//     public void MarkAsUsed()
//     {
//         LastUsedAt = DateTime.UtcNow;
//     }

//     public bool IsExpired()
//     {
//         return DateTime.UtcNow>=ExpiresAt;
//     }

//     public bool IsRevoked()
//     {
//         return RevokedAt.HasValue;
//     }

//     public bool IsValid()
//     {
//         return !IsExpired() && !IsRevoked();
//     }
// }