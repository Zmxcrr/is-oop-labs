using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Models.MoneyModel;
using Npgsql;

namespace Lab5.Infrastructure.DataAccess.Repositories;

public class BalanceRepository : IBalanceRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public BalanceRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public async Task<Money?> FindBalanceByAccountIdAsync(long accountId)
    {
        const string sql = """
                           SELECT balance
                           FROM accounts
                           WHERE account_id = :accountId;
                           """;

        NpgsqlConnection connection = await _connectionProvider
            .GetConnectionAsync(default)
            .ConfigureAwait(true);

        using var command = new NpgsqlCommand(sql, connection);
        command.AddParameter("accountId", accountId);

        using NpgsqlDataReader reader = await command
            .ExecuteReaderAsync()
            .ConfigureAwait(true);

        if (!await reader.ReadAsync().ConfigureAwait(true))
            return null;

        return new Money(reader.GetDecimal(0));
    }

    public async Task<bool> SetBalanceAsync(long accountId, Money money)
    {
        decimal balance = money.Amount;
        const string sql = """
                           UPDATE accounts
                           SET balance = :balance
                           WHERE account_id = :accountId;
                           """;

        NpgsqlConnection connection = await _connectionProvider
            .GetConnectionAsync(default)
            .ConfigureAwait(true);

        using var command = new NpgsqlCommand(sql, connection);

        command.AddParameter("accountId", accountId).AddParameter("balance", balance);

        int rows = await command.ExecuteNonQueryAsync().ConfigureAwait(true);
        return rows == 1;
    }
}