using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Data.Tickets;

internal sealed class RefTicketConfiguration : IEntityTypeConfiguration<RefTicket>
{
    public void Configure(EntityTypeBuilder<RefTicket> builder)
    {
        builder.ToView(Constants.TableNames.Ticket);

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status)
            .HasColumnName(nameof(Ticket.TicketStatusId));
    }
}
