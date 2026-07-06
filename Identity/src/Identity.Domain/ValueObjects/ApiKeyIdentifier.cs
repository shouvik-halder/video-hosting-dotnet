using Identity.Domain.Common;

namespace Identity.Domain.ValueObjects;

public sealed class ApiKeyIdentifier : ValueObject
{
    public string Value;

    private ApiKeyIdentifier(string value)
    {
        Value = value;
    }
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static ApiKeyIdentifier Create(string apiKeyId)
    {
        if(string.IsNullOrWhiteSpace(apiKeyId))
            throw new ArgumentException("Api Key cannot be empty");

        return new ApiKeyIdentifier(apiKeyId);
    }

    public override string ToString()
    {
        return Value;
    }
}