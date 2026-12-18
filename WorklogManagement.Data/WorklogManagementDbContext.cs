using Microsoft.EntityFrameworkCore;
using WorklogManagement.Data.Absences;
using WorklogManagement.Data.Core;
using WorklogManagement.Data.Tickets;
using WorklogManagement.Data.Worklogs;
using WorklogManagement.Data.WorkTimes;

namespace WorklogManagement.Data;

public class WorklogManagementDbContext(DbContextOptions<WorklogManagementDbContext> options) : BaseDbContext(options)
{
    public DbSet<Absence> Absences => Set<Absence>();
    public DbSet<AbsenceTypeLookup> AbsenceTypes => Set<AbsenceTypeLookup>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();
    public DbSet<TicketStatusLookup> TicketStatuses => Set<TicketStatusLookup>();
    public DbSet<TicketStatusLog> TicketStatusLogs => Set<TicketStatusLog>();
    public DbSet<WorkTime> WorkTimes => Set<WorkTime>();
    public DbSet<WorkTimeTypeLookup> WorkTimeTypes => Set<WorkTimeTypeLookup>();
    public DbSet<Worklog> Worklogs => Set<Worklog>();
    public DbSet<WorklogAttachment> WorklogAttachments => Set<WorklogAttachment>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(
            new TicketStatusLogSaveChangesInterceptor(),
            new TicketDetailsSaveChangesInterceptor());
    }

    protected override void ConfigureAdditionalModelAspects(ModelBuilder modelBuilder)
    {
        modelBuilder.HasCollation(Constants.SearchCollation, locale: "und-u-ks-level2", provider: "icu", deterministic: false);
    }
}
