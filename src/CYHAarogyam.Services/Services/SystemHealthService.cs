using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Data.Context;

namespace CYHAarogyam.Services.Services;

/// <summary>
/// Shared health service used by both Web and Mobile API layers.
/// </summary>
public sealed class SystemHealthService(
    IDbConnectionFactory connectionFactory,
    IUnitOfWork unitOfWork) : ISystemHealthService
{
    public SystemHealthDto GetStatus() => new()
    {
        Application = "CYHAarogyam",
        Status = "Ready",
        UtcTimestamp = DateTime.UtcNow,
        DatabaseConfigured = connectionFactory.IsConfigured
    };

    public async Task<SystemHealthDto> CheckLiveHealthAsync()
    {
        var dbHealthy = connectionFactory.IsConfigured && await unitOfWork.Common.CheckDatabaseAsync();

        return new SystemHealthDto
        {
            Application = "CYHAarogyam",
            Status = dbHealthy ? "Healthy" : "DatabaseUnavailable",
            UtcTimestamp = DateTime.UtcNow,
            DatabaseConfigured = dbHealthy
        };
    }
}
