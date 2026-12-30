using CYHAarogyam.Core.Common;
using CYHAarogyam.Data.Context;
using Microsoft.Data.SqlClient;

namespace CYHAarogyam.Services.Fallback;

/// <summary>
/// Executes primary SQL Server Stored Procedures and falls back to SampleFallbackData ONLY when DB is unreachable.
/// </summary>
public sealed class FallbackRunner(
    IDbConnectionFactory connectionFactory,
    DataResilienceSettings settings)
{
    public async Task<T> RunAsync<T>(Func<Task<T>> dbAction, Func<T> fallbackFactory)
    {
        if (!settings.EnableSampleFallbackOnDbFailure)
        {
            return await dbAction();
        }

        if (!connectionFactory.IsConfigured)
        {
            return fallbackFactory();
        }

        try
        {
            return await dbAction();
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException or TimeoutException)
        {
            return fallbackFactory();
        }
    }
}
