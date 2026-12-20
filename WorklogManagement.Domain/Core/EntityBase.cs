using System.Text.Json.Serialization;

namespace WorklogManagement.Domain.Core;

public abstract class EntityBase
{
    [JsonInclude]
    public int Id { get; private init; }

    protected EntityBase(int id)
    {
        Id = id;
    }

    protected EntityBase() { }

    [JsonIgnore]
    public uint RowVersion { get; private init; }
}
