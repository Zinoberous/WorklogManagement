using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.WorkTimes;

namespace WorklogManagement.Data.WorkTimes;

internal sealed class WorkTimeTypeLookupConfiguration : IEntityTypeConfiguration<WorkTimeTypeLookup>
{
    public void Configure(EntityTypeBuilder<WorkTimeTypeLookup> builder)
    {
        builder.ConfigureTypeDefinitionEntity(Constants.TableNames.WorkTimeType);
        builder.HasData<WorkTimeTypeLookup, WorkTimeType>();
    }
}
