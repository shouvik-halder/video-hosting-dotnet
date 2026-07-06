using Identity.Domain.Common;

namespace Identity.Domain.ValueObjects;

public sealed class ApiKeyName : ValueObject
{
    public string Value;

    private ApiKeyName(string value)
    {
        Value = value;
    }
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static ApiKeyName Create(string apiKeyId)
    {
        if(string.IsNullOrWhiteSpace(apiKeyId))
            throw new ArgumentException("Api Key cannot be empty");

        return new ApiKeyName(apiKeyId);
    }

    public override string ToString()
    {
        return Value;
    }
}