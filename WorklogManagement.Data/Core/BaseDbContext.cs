using Microsoft.EntityFrameworkCore;

namespace WorklogManagement.Data.Core;

public abstract class BaseDbContext(DbContextOptions options) : DbContext(options)
{
    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

        ConfigureAdditionalModelAspects(modelBuilder);
    }

    protected virtual void ConfigureAdditionalModelAspects(ModelBuilder modelBuilder) { }
}
