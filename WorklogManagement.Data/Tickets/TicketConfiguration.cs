using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.Data.Tickets;

internal sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ConfigureEntity(Constants.TableNames.Ticket);

        builder.Property(x => x.RefId)
            .IsRequired(false);

        builder.HasOne<Ticket>()
            .WithMany()
            .HasForeignKey(x => x.RefId);

        builder.HasOne(x => x.Ref)
            .WithMany()
            .HasForeignKey(x => x.RefId);

        builder.Navigation(x => x.Ref)
            .UsePropertyAccessMode(PropertyAccessMode.Field)
            .AutoInclude();

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(255)
            .UseCollation(Constants.SearchCollation);

        builder.Property(x => x.Description)
            .IsRequired(false)
            .UseCollation(Constants.SearchCollation);

        builder.Property(x => x.TicketStatusId)
            .IsRequired();

        builder.HasOne<TicketStatusLookup>()
            .WithMany()
            .HasForeignKey(x => x.TicketStatusId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Ignore(x => x.Status);

        builder.Ignore(x => x.StatusNote);

        builder.Ignore(x => x.StatusStartedAt);

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasMany(x => x.Attachments)
            .WithOne()
            .HasForeignKey(x => x.TicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Attachments)
            .AutoInclude();

        builder.Ignore(x => x.TimeSpent);
    }
}
