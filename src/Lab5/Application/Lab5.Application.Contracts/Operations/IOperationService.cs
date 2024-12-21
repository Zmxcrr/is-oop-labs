using Lab5.Application.Models.MoneyModel;
using Lab5.Application.Models.Operations;

namespace Lab5.Application.Contracts.Operations;

public interface IOperationService
{
    void CreateOperationLog(long accountId, OperationType operationType, Money amount, MoneyOperationResult result);

    IEnumerable<OperationLog> OperationLogsByAccountId(long accountId, int count);
}