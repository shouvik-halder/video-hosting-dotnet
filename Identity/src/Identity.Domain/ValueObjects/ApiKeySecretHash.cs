using Identity.Domain.Common;

namespace Identity.Domain.ValueObjects;

public sealed class ApiKeySecretHash : ValueObject
{
    public string Value;

    private ApiKeySecretHash(string value)
    {
        Value = value;
    }
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static ApiKeySecretHash Create(string apiKeyId)
    {
        if(string.IsNullOrWhiteSpace(apiKeyId))
            throw new ArgumentException("Api Key cannot be empty");

        return new ApiKeySecretHash(apiKeyId);
    }

    public override string ToString()
    {
        return Value;
    }
}