using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Absences;

namespace WorklogManagement.Data.Absences;

internal sealed class AbsenceConfiguration : IEntityTypeConfiguration<Absence>
{
    public void Configure(EntityTypeBuilder<Absence> builder)
    {
        builder.ConfigureEntity(Constants.TableNames.Absence);

        builder.Property(x => x.AbsenceTypeId)
            .IsRequired();

        builder.HasOne<AbsenceTypeLookup>()
            .WithMany()
            .HasForeignKey(x => x.AbsenceTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Ignore(x => x.Type);

        builder.Property(x => x.Date)
            .IsRequired();

        builder.Property(x => x.DurationSeconds)
            .IsRequired();

        builder.Ignore(x => x.Duration);

        builder.Property(x => x.Note)
            .IsRequired(false);
    }
}
