namespace WorklogManagement.Domain.Core;

public abstract class TypeDefinitionEntity : Entity
{
    protected TypeDefinitionEntity(int id)
    {
        Id = id;
    }

    public required string Name { get; init; }
}
