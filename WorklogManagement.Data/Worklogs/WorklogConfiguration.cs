using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Tickets;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.Data.Worklogs;

internal sealed class WorklogConfiguration : IEntityTypeConfiguration<Worklog>
{
    public void Configure(EntityTypeBuilder<Worklog> builder)
    {
        builder.ConfigureEntity(Constants.TableNames.Worklog);

        builder.Property(x => x.TicketId)
            .IsRequired();

        builder.HasOne<Ticket>()
            .WithMany()
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Ticket)
            .WithMany()
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.ClientNoAction);

        builder.Navigation(x => x.Ticket)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .AutoInclude();

        builder.Property(x => x.Date)
            .IsRequired();

        builder.Property(x => x.TimeSpentSeconds)
            .IsRequired();

        builder.Ignore(x => x.TimeSpent);

        builder.Property(x => x.Description)
            .IsRequired(false)
            .UseCollation(Constants.SearchCollation);

        builder.HasMany(x => x.Attachments)
            .WithOne()
            .HasForeignKey(x => x.WorklogId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Attachments)
            .AutoInclude();
    }
}
