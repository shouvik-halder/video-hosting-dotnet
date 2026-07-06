using Identity.Domain.Common;

namespace Identity.Domain.ValueObjects;

public class PasswordHash : ValueObject
{
    public string Value { get; }
    private PasswordHash(string value)
    {
        Value = value;
    }
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static PasswordHash Create(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Password hash cannot be empty");

        return new PasswordHash(hash);
    }

    public override string ToString()
    {
        return Value;
    }
}