using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CYHAarogyam.Data.Context;

/// <summary>
/// Default SQL Server connection factory reading DefaultConnection from configuration.
/// </summary>
public sealed class SqlConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private readonly string? _connectionString = configuration.GetConnectionString("DefaultConnection");

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_connectionString);

    public IDbConnection CreateConnection()
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        }

        return new SqlConnection(_connectionString);
    }
}
