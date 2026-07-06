namespace Project.Domain.Common;

public abstract class Entity<Tid>
{
    public Tid Id { get; protected set; } = default!;

    protected Entity()
    {

    }

    protected Entity(Tid id)
    {
        Id = id;
    }

}
