using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using WorklogManagement.Data.Core;

namespace WorklogManagement.Migrations.Core;

public abstract class BaseDesignTimeDbContextFactory<T>(
    string? migrationsHistoryTableSchema = null,
    string migrationsHistoryTable = "__MigrationsHistory",
    string connectionName = "DefaultConnection")
    : IDesignTimeDbContextFactory<T>
    where T : BaseDbContext
{
    private readonly string? _migrationsHistoryTableSchema = migrationsHistoryTableSchema;
    private readonly string _migrationsHistoryTable = migrationsHistoryTable;
    private readonly string _connectionName = connectionName;

    public T CreateDbContext(string[] args)
    {
        var basePath = Directory.GetCurrentDirectory();

        var builder = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true);

        var configuration = builder.Build();

        var connectionString = configuration.GetConnectionString(_connectionName);
        var optionsBuilder = new DbContextOptionsBuilder<T>();

        var migrationsAssembly = GetType().Assembly.GetName().Name;

        optionsBuilder.UseNpgsql(
            connectionString,
            x =>
            {
                x.MigrationsAssembly(migrationsAssembly);
                x.MigrationsHistoryTable(_migrationsHistoryTable, _migrationsHistoryTableSchema);
            });

        return (T)Activator.CreateInstance(typeof(T), optionsBuilder.Options)!;
    }
}
