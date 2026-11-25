using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace OpenHarbor.Services;

public sealed class TempDirectoryHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var systemTempPath = Path.GetTempPath();
        var aspNetCoreTempPath = Environment.GetEnvironmentVariable("ASPNETCORE_TEMP");
        if (string.IsNullOrWhiteSpace(aspNetCoreTempPath))
            aspNetCoreTempPath = systemTempPath;

        var systemTemp = CheckDirectory(systemTempPath);
        var aspNetCoreTemp = CheckDirectory(aspNetCoreTempPath);

        var data = new Dictionary<string, object>
        {
            ["systemTempPath"] = systemTempPath,
            ["systemTempExists"] = systemTemp.Exists,
            ["systemTempWritable"] = systemTemp.Writable,
            ["aspNetCoreTempPath"] = aspNetCoreTempPath,
            ["aspNetCoreTempExists"] = aspNetCoreTemp.Exists,
            ["aspNetCoreTempWritable"] = aspNetCoreTemp.Writable
        };
        if (systemTemp.Error is not null)
            data["systemTempError"] = systemTemp.Error;
        if (aspNetCoreTemp.Error is not null)
            data["aspNetCoreTempError"] = aspNetCoreTemp.Error;

        var result = systemTemp.Exists && systemTemp.Writable && aspNetCoreTemp.Exists && aspNetCoreTemp.Writable
            ? HealthCheckResult.Healthy("Temporary directories exist and are writable.", data: data)
            : HealthCheckResult.Unhealthy("A temporary directory is missing or not writable.", data: data);

        return Task.FromResult(result);
    }

    private static (bool Exists, bool Writable, string? Error) CheckDirectory(string path)
    {
        if (!Directory.Exists(path))
            return (false, false, null);

        var probePath = Path.Combine(path, Path.GetRandomFileName());
        try
        {
            using (File.Create(probePath)) { }
            File.Delete(probePath);
            return (true, true, null);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            try { File.Delete(probePath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return (true, false, exception.Message);
        }
    }
}
