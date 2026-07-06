using Project.Domain.Common;

namespace Project.Domain.ValueObjects;

public sealed class ProjectDescription : ValueObject
{
    public string Value { get; }

    private ProjectDescription(string value)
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

    public static ProjectDescription Create(string projectDescription)
    {
        if (string.IsNullOrWhiteSpace(projectDescription))
            throw new ArgumentException("Project description cannot be empty");

        return new ProjectDescription(projectDescription);
    }
}
