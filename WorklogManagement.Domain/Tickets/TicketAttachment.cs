using WorklogManagement.Domain.Core;

namespace WorklogManagement.Domain.Tickets;

public class TicketAttachment : AttachmentEntity
{
    public int TicketId { get; set; }
}
