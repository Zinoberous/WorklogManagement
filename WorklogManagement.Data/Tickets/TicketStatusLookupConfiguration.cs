using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Data.Tickets;

internal sealed class TicketStatusLookupConfiguration : IEntityTypeConfiguration<TicketStatusLookup>
{
    public void Configure(EntityTypeBuilder<TicketStatusLookup> builder)
    {
        builder.ConfigureTypeDefinitionEntity(Constants.TableNames.TicketStatus);
        builder.HasData<TicketStatusLookup, TicketStatus>();
    }
}
