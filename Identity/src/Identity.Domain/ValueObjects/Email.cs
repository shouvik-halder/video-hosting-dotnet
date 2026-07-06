using Identity.Domain.Common;

namespace Identity.Domain.ValueObjects;

public sealed class Email : ValueObject
{
    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.");

        email = email.Trim().ToLowerInvariant();

        if (!email.Contains('@'))
            throw new ArgumentException("Invalid email");

        return new Email(email);
    }

    public override string ToString()
    {
        return Value;
    }
}