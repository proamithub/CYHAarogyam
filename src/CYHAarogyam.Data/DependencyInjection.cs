using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Data.Context;
using Microsoft.Extensions.DependencyInjection;

namespace CYHAarogyam.Data;

/// <summary>
/// Registers Data layer dependencies (SQL Connection Factory and Unit of Work).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddDataLayer(this IServiceCollection services)
    {
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
        return services;
    }
}
