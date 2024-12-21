using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts.Operations;
using Lab5.Application.Models.MoneyModel;
using Lab5.Application.Models.Operations;

namespace Lab5.Application.Operations;

public class OperationService : IOperationService
{
    private readonly IOperationRepository _operationRepository;

    public OperationService(IOperationRepository operationRepository)
    {
        _operationRepository = operationRepository;
    }

    public void CreateOperationLog(long accountId, OperationType operationType, Money amount, MoneyOperationResult result)
    {
        OperationResult resultEnum = result switch
        {
            MoneyOperationResult.Success => OperationResult.Success,
            _ => OperationResult.Rejected,
        };

        _operationRepository
            .AddOperationLogAsync(accountId, DateTime.Now, operationType, amount, resultEnum)
            .GetAwaiter()
            .GetResult();
    }

    public IEnumerable<OperationLog> OperationLogsByAccountId(long accountId, int count = 5)
    {
        IAsyncEnumerable<OperationLog> historyAsync = _operationRepository.GetAccountHistoryAsync(accountId, count);

        return historyAsync.ToBlockingEnumerable();
    }
}