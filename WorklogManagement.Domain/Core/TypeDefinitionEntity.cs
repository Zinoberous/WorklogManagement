namespace WorklogManagement.Domain.Core;

public abstract class TypeDefinitionEntity : EntityBase
{
    protected TypeDefinitionEntity(int id) : base(id) { }

    protected TypeDefinitionEntity() { }

    public required string Name { get; init; }
}
