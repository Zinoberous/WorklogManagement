using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.WorkTimes;

namespace WorklogManagement.Data.WorkTimes;

internal sealed class WorkTimeConfiguration : IEntityTypeConfiguration<WorkTime>
{
    public void Configure(EntityTypeBuilder<WorkTime> builder)
    {
        builder.ConfigureEntity(Constants.TableNames.WorkTime);

        builder.Property(x => x.WorkTimeTypeId)
            .IsRequired();

        builder.HasOne<WorkTimeTypeLookup>()
            .WithMany()
            .HasForeignKey(x => x.WorkTimeTypeId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Ignore(x => x.Type);

        builder.Property(x => x.Date)
            .IsRequired();

        builder.Property(x => x.ExpectedSeconds)
            .IsRequired();

        builder.Ignore(x => x.Expected);

        builder.Property(x => x.ActualSeconds)
            .IsRequired();

        builder.Ignore(x => x.Actual);

        builder.Property(x => x.Note)
            .IsRequired(false);
    }
}
