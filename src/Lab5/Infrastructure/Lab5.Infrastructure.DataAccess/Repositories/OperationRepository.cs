using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Models.MoneyModel;
using Lab5.Application.Models.Operations;
using Npgsql;

namespace Lab5.Infrastructure.DataAccess.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public OperationRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public async Task<bool> AddOperationLogAsync(long accountId, DateTime dateTime, OperationType operationType, Money amount, OperationResult result)
    {
        decimal value = amount.Amount;
        const string sql = """
                           INSERT INTO operations_history (operation_date, account_id, operation_type, operation_amount, operation_result)
                           VALUES (:dateTime, :accountId, :operationType, :value, :result);
                           """;

        NpgsqlConnection connection = await _connectionProvider
            .GetConnectionAsync(default)
            .ConfigureAwait(true);

        using var command = new NpgsqlCommand(sql, connection);
        command
            .AddParameter("dateTime", dateTime)
            .AddParameter("accountId", accountId)
            .AddParameter("operationType", operationType)
            .AddParameter("value", value)
            .AddParameter("result", result);

        int rows = await command.ExecuteNonQueryAsync().ConfigureAwait(true);
        return rows == 1;
    }

    public async IAsyncEnumerable<OperationLog> GetAccountHistoryAsync(long accountId, int count)
    {
        const string sql = """
                           SELECT operation_id, operation_date, operation_amount, operation_type, operation_result
                           FROM operations_history
                           WHERE account_id = :accountId
                           ORDER BY operation_date DESC LIMIT :count;
                           """;

        NpgsqlConnection connection = await _connectionProvider
            .GetConnectionAsync(default)
            .ConfigureAwait(true);

        using var command = new NpgsqlCommand(sql, connection);
        command
            .AddParameter("accountId", accountId)
            .AddParameter("count", count);

        NpgsqlDataReader reader = await command
            .ExecuteReaderAsync()
            .ConfigureAwait(true);

        while (await reader.ReadAsync().ConfigureAwait(true))
        {
            var log = new OperationLog(
                Id: reader.GetInt64(0),
                TimeStamp: reader.GetDateTime(1),
                AccountId: accountId,
                Money: new Money(reader.GetDecimal(2)),
                OperationType: await reader.GetFieldValueAsync<OperationType>(3).ConfigureAwait(true),
                Result: await reader.GetFieldValueAsync<OperationResult>(4).ConfigureAwait(true));

            yield return log;
        }
    }
}