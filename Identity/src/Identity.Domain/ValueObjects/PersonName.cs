using System.Globalization;
using Identity.Domain.Common;

namespace Identity.Domain.ValueObjects;

public sealed class PersonName : ValueObject
{
    public string Value { get; }

    private PersonName(string value)
    {
        Value = value;
    }
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }

    public static PersonName Create(string personName)
    {
        if (string.IsNullOrWhiteSpace(personName))
            throw new ArgumentException("Person name cannot be empty");

        personName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(personName.ToLower());
        return new PersonName(personName);
    }
}