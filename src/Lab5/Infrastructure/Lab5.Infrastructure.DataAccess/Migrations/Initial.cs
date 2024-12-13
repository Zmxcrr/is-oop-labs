using Itmo.Dev.Platform.Postgres.Migrations;

namespace Lab5.Infrastructure.DataAccess.Migrations;

[FluentMigrator.Migration(1, "Initial")]
public class Initial : SqlMigration
{
    protected override string GetUpSql(IServiceProvider serviceProvider) =>
        """
        CREATE TYPE operation_result AS enum
        (
            'success',
            'fail'
        );
        
        CREATE TYPE operation_type AS enum
        (
            'deposit',
            'withdrawal'
        );

        CREATE TABLE accounts
        (
            account_id bigint primary key generated always as identity,
            pin_code integer not null,
            balance decimal not null
        );
        
        CREATE TABLE operations_history
        (
            operation_id bigint primary key generated always as identity,
            operation_date timestamp with time zone not null,
            account_id bigint not null references accounts(account_id),
            operation_type operation_type not null,
            operation_amount decimal not null,
            operation_result operation_result not null
        );
        """;

    protected override string GetDownSql(IServiceProvider serviceProvider) =>
        """
        DROP TABLE operation_history;
        DROP TABLE accounts;

        DROP TYPE operation_result;
        DROP TYPE operation_type;
        """;
}