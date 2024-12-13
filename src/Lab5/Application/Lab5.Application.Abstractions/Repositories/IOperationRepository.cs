using Lab5.Application.Models.MoneyModel;
using Lab5.Application.Models.Operations;

namespace Lab5.Application.Abstractions.Repositories;

public interface IOperationRepository
{
    Task<bool> AddOperationLogAsync(
        long accountId,
        DateTime dateTime,
        OperationType operationType,
        Money amount,
        OperationResult result);

    IAsyncEnumerable<OperationLog> GetAccountHistoryAsync(long accountId, int count);
}