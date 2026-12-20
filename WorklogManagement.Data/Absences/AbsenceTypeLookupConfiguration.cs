using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Absences;

namespace WorklogManagement.Data.Absences;

internal sealed class AbsenceTypeLookupConfiguration : IEntityTypeConfiguration<AbsenceTypeLookup>
{
    public void Configure(EntityTypeBuilder<AbsenceTypeLookup> builder)
    {
        builder.ConfigureTypeDefinitionEntity(Constants.TableNames.AbsenceType);
        builder.HasData<AbsenceTypeLookup, AbsenceType>();
    }
}
