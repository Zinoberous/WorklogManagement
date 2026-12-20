namespace WorklogManagement.Domain.Core;

public abstract class Entity : EntityBase
{
    protected Entity(int id) : base(id) { }

    protected Entity() { }
}
