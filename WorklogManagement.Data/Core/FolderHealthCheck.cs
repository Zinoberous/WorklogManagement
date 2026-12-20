using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace WorklogManagement.Data.Core;

/// <summary>
/// Health Check für ein Datei- oder Verzeichnis-Pfad.
/// </summary>
public class FolderHealthCheck(string path) : IHealthCheck
{
    private readonly string _path = path;

    /// <inheritdoc/>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;

        var failStatus = context.Registration?.FailureStatus;

        if (string.IsNullOrWhiteSpace(_path) || Path.GetInvalidPathChars().Any(_path.Contains))
        {
            var errorMessage = $"Ungültiger Pfad: {_path}";

            return failStatus == HealthStatus.Degraded
                ? HealthCheckResult.Degraded(errorMessage)
                : HealthCheckResult.Unhealthy(errorMessage);
        }
        else if (!Directory.Exists(_path))
        {
            var errorMessage = $"Verzeichnis existiert nicht: {_path}";

            return failStatus == HealthStatus.Degraded
                ? HealthCheckResult.Degraded(errorMessage)
                : HealthCheckResult.Unhealthy(errorMessage);
        }

        return HealthCheckResult.Healthy($"Verzeichnis existiert: {_path}");
    }
}
