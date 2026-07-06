using Project.Domain.Common;

namespace Project.Domain.ValueObjects;

public sealed class ProjectName : ValueObject
{
    public string Value { get; }

    private ProjectName(string value)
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

    public static ProjectName Create(string projectName)
    {
        if (string.IsNullOrWhiteSpace(projectName))
            throw new ArgumentException("Project name cannot be empty");

        return new ProjectName(projectName);
    }
}