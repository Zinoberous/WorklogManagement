using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WorklogManagement.Data.Tickets;

internal sealed class TicketDetailsConfiguration : IEntityTypeConfiguration<TicketDetails>
{
    public void Configure(EntityTypeBuilder<TicketDetails> builder)
    {
        builder.HasKey(x => x.TicketId);

        builder.ToSqlQuery($"""
            SELECT ticket."Id" AS "TicketId",
                   ticket."TicketStatusId" AS "Status",
                   latest."StartedAt" AS "StatusStartedAt",
                   latest."Note" AS "StatusNote",
                   COALESCE((
                       SELECT SUM(worklog."TimeSpentSeconds")
                       FROM "{Constants.TableNames.Worklog}" AS worklog
                       WHERE worklog."TicketId" = ticket."Id"
                   ), 0) AS "TimeSpentSeconds"
            FROM "{Constants.TableNames.Ticket}" AS ticket
            LEFT JOIN LATERAL (
                SELECT status_log."StartedAt", status_log."Note"
                FROM "{Constants.TableNames.TicketStatusLog}" AS status_log
                WHERE status_log."TicketId" = ticket."Id"
                ORDER BY status_log."StartedAt" DESC, status_log."Id" DESC
                LIMIT 1
            ) AS latest ON TRUE
            """);
    }
}
