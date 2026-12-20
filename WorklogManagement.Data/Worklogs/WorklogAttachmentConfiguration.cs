using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorklogManagement.Data.Core;
using WorklogManagement.Domain.Worklogs;

namespace WorklogManagement.Data.Worklogs;

internal sealed class WorklogAttachmentConfiguration : IEntityTypeConfiguration<WorklogAttachment>
{
    public void Configure(EntityTypeBuilder<WorklogAttachment> builder)
    {
        builder.ConfigureAttachmentEntity(Constants.TableNames.WorklogAttachment);

        builder.Property(x => x.WorklogId)
            .IsRequired();

        builder.HasIndex(x => new { x.WorklogId, x.Name })
            .IsUnique();
    }
}
