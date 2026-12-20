using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.Tickets;

public class TicketAttachment : AttachmentEntity
{
    public required int TicketId { get; set; }
}
