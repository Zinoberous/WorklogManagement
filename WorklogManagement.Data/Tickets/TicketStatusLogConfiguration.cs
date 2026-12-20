using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Data.Tickets;

internal sealed class TicketStatusLogConfiguration : IEntityTypeConfiguration<TicketStatusLog>
{
    public void Configure(EntityTypeBuilder<TicketStatusLog> builder)
    {
        builder.ConfigureEntity(Constants.TableNames.TicketStatusLog);

        builder.Property(x => x.TicketId)
            .IsRequired();

        builder.HasOne<Ticket>()
            .WithMany()
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.TicketStatusId)
            .IsRequired();

        builder.HasOne<TicketStatusLookup>()
            .WithMany()
            .HasForeignKey(x => x.TicketStatusId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Ignore(x => x.Status);

        builder.Property(x => x.StartedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.Note)
            .IsRequired(false);
    }
}
