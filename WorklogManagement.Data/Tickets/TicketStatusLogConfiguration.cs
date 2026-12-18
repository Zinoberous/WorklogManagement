using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;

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

        builder.Ignore(x => x.Status);

        builder.HasOne<TicketStatusLookup>()
            .WithMany()
            .HasForeignKey(x => x.TicketStatusId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Property(x => x.StartedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.Note)
            .IsRequired(false);
    }
}
