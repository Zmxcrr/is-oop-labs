using Itmo.Dev.Platform.Postgres.Connection;
using Itmo.Dev.Platform.Postgres.Extensions;
using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Models.Accounts;
using Npgsql;

namespace Lab5.Infrastructure.DataAccess.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly IPostgresConnectionProvider _connectionProvider;

    public AccountRepository(IPostgresConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public async Task<Account?> FindAccountById(long accountId)
    {
        const string sql = """
                           SELECT account_id, pin_code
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

        if (await reader.ReadAsync().ConfigureAwait(true) is false)
            return null;

        return new Account(
            Id: reader.GetInt64(0),
            PinCode: new PinCode(reader.GetInt32(1)));
    }

    public async Task<long> AddAccountAsync(Account account)
    {
        int pinCode = account.PinCode.Value;

        const string sql = """
                           INSERT INTO accounts (pin_code, balance)
                           VALUES (:pinCode, 0);

                           SELECT account_id
                           FROM accounts
                           ORDER BY account_id DESC LIMIT 1;
                           """;

        NpgsqlConnection connection = await _connectionProvider
            .GetConnectionAsync(default)
            .ConfigureAwait(true);

        using var command = new NpgsqlCommand(sql, connection);
        command.AddParameter("pinCode", pinCode);

        using NpgsqlDataReader reader = await command
            .ExecuteReaderAsync()
            .ConfigureAwait(true);

        if (!await reader.ReadAsync().ConfigureAwait(true))
            return -1;

        return reader.GetInt64(0);
    }

    public async Task<bool> SetPinCodeAsync(long accountId, int newPinCode)
    {
        const string sql = """
                           UPDATE accounts
                           SET pin_code = :newPinCode
                           WHERE account_id = :accountId;
                           """;

        NpgsqlConnection connection = await _connectionProvider
            .GetConnectionAsync(default)
            .ConfigureAwait(true);

        using var command = new NpgsqlCommand(sql, connection);
        command.AddParameter("accountId", accountId).AddParameter("newPinCode", newPinCode);

        return await command.ExecuteNonQueryAsync().ConfigureAwait(true) == 1;
    }
}