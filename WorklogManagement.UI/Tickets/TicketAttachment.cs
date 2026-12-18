namespace WorklogManagement.UI.Tickets;

public record TicketAttachment : Attachment
{
    public int TicketId { get; set; }
}
