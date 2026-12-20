using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Data.Tickets;

internal sealed class TicketAttachmentConfiguration : IEntityTypeConfiguration<TicketAttachment>
{
    public void Configure(EntityTypeBuilder<TicketAttachment> builder)
    {
        builder.ConfigureAttachmentEntity(Constants.TableNames.TicketAttachment);

        builder.Property(x => x.TicketId)
            .IsRequired();

        builder.HasIndex(x => new { x.TicketId, x.Name })
            .IsUnique();
    }
}
