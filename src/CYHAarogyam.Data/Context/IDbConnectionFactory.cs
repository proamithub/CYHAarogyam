using System.Data;

namespace CYHAarogyam.Data.Context;

/// <summary>
/// Creates SQL Server connections configured for the application.
/// </summary>
public interface IDbConnectionFactory
{
    bool IsConfigured { get; }
    IDbConnection CreateConnection();
}
