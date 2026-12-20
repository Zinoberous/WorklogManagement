using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WorklogManagement.Data.Core;

namespace WorklogManagement.Data;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddWorklogManagementService(
            string attachmentsBaseDir,
            Action<DbContextOptionsBuilder> configureDbContextOptions)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(attachmentsBaseDir);
            ArgumentNullException.ThrowIfNull(configureDbContextOptions);

            services
                .AddHealthChecks()
                .AddTypeActivatedCheck<FolderHealthCheck>(Path.GetFileName(Path.TrimEndingDirectorySeparator(attachmentsBaseDir)), attachmentsBaseDir);

            services
                .AddDbContextFactory<WorklogManagementDbContext>(configureDbContextOptions)
                .AddHealthChecks()
                .AddDbContextCheck<WorklogManagementDbContext>(
                    name: "dbcontext",
                    tags: ["db", "sql", "ef"]);

            services.AddHttpClient();

            services.AddTransient<IWorklogManagementService>(provider => new WorklogManagementService(
                provider.GetRequiredService<IDbContextFactory<WorklogManagementDbContext>>(),
                provider.GetRequiredService<IHttpClientFactory>(),
                Path.GetFullPath(attachmentsBaseDir)));

            return services;
        }
    }
}
