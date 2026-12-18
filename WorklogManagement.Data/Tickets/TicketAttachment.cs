using WorklogManagement.Data.Core;

namespace WorklogManagement.Data.Tickets;

public class TicketAttachment : AttachmentEntity
{
    public required int TicketId { get; set; }
}
