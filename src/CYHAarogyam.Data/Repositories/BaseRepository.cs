using System.Data;
using CYHAarogyam.Core.Common;
using Dapper;

namespace CYHAarogyam.Data.Repositories;

/// <summary>
/// Shared Stored-Procedure-only data access helper.
/// Inline SQL text is intentionally disallowed across all repositories.
/// </summary>
public abstract class BaseRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
{
    protected async Task<IReadOnlyList<T>> QueryAsync<T>(string storedProcedure, object? parameters = null)
    {
        var connection = getOpenConnection();
        var items = await connection.QueryAsync<T>(
            storedProcedure,
            parameters,
            transaction: getTransaction(),
            commandType: CommandType.StoredProcedure);

        return items.AsList();
    }

    protected Task<T?> QueryFirstOrDefaultAsync<T>(string storedProcedure, object? parameters = null)
    {
        var connection = getOpenConnection();
        return connection.QueryFirstOrDefaultAsync<T>(
            storedProcedure,
            parameters,
            transaction: getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    protected Task<int> ExecuteAsync(string storedProcedure, object? parameters = null)
    {
        var connection = getOpenConnection();
        return connection.ExecuteAsync(
            storedProcedure,
            parameters,
            transaction: getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    protected Task<T?> ExecuteScalarAsync<T>(string storedProcedure, object? parameters = null)
    {
        var connection = getOpenConnection();
        return connection.ExecuteScalarAsync<T>(
            storedProcedure,
            parameters,
            transaction: getTransaction(),
            commandType: CommandType.StoredProcedure);
    }

    protected async Task<TResult> QueryMultipleAsync<TResult>(
        string storedProcedure,
        Func<SqlMapper.GridReader, Task<TResult>> mapResult,
        object? parameters = null)
    {
        var connection = getOpenConnection();
        using var reader = await connection.QueryMultipleAsync(
            storedProcedure,
            parameters,
            transaction: getTransaction(),
            commandType: CommandType.StoredProcedure);

        return await mapResult(reader);
    }

    protected Task<PagedResult<T>> QueryPagedAsync<T>(
        string storedProcedure,
        object parameters,
        int pageNumber,
        int pageSize)
    {
        var safePage = pageNumber < 1 ? 1 : pageNumber;
        var safeSize = pageSize < 1 ? 12 : pageSize;

        return QueryMultipleAsync(storedProcedure, async reader =>
        {
            var items = (await reader.ReadAsync<T>()).AsList();
            var totalCount = await reader.ReadFirstOrDefaultAsync<int>();

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = safePage,
                PageSize = safeSize
            };
        }, parameters);
    }
}
