namespace WorklogManagement.Data;

internal static class Constants
{
    internal const string SearchCollation = "db_search";

    internal static class TableNames
    {
        internal const string Absence = nameof(Absence);
        internal const string AbsenceType = nameof(AbsenceType);
        internal const string Ticket = nameof(Ticket);
        internal const string TicketAttachment = nameof(TicketAttachment);
        internal const string TicketStatus = nameof(TicketStatus);
        internal const string TicketStatusLog = nameof(TicketStatusLog);
        internal const string Worklog = nameof(Worklog);
        internal const string WorklogAttachment = nameof(WorklogAttachment);
        internal const string WorkTime = nameof(WorkTime);
        internal const string WorkTimeType = nameof(WorkTimeType);
    }
}
